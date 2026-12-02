using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Flexarr.Api.Podcasts;
using Flexarr.Core.Data;
using Flexarr.Metadata;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Flexarr.Api.Tests;

/// <summary>Stands in for podcast hosts and Apple's directory: answers by full URL, with ETags and ranges.</summary>
public sealed class FakePodcastHost : HttpMessageHandler
{
    public ConcurrentDictionary<string, (byte[] Body, string Type)> Files { get; } = new();

    /// <summary>Redirects by URL: (status, where to).</summary>
    public ConcurrentDictionary<string, (int Status, string Location)> Redirects { get; } = new();

    public ConcurrentQueue<HttpRequestMessage> Requests { get; } = new();

    /// <summary>URLs whose fetch fails in a way no HTTP error handling expects.</summary>
    public ConcurrentDictionary<string, bool> Broken { get; } = new();

    /// <summary>URLs whose answer waits until the gate opens (a host that takes the connection and says nothing).</summary>
    public ConcurrentDictionary<string, TaskCompletionSource> Gates { get; } = new();

    public void Feed(string url, string xml) => Files[url] = (Encoding.UTF8.GetBytes(xml), "application/rss+xml");

    public void Json(string url, string json) => Files[url] = (Encoding.UTF8.GetBytes(json), "application/json");

    public static string ETag(byte[] body) => $"\"{Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(body))[..16]}\"";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (Gates.TryGetValue(request.RequestUri!.AbsoluteUri, out var gate))
        {
            await gate.Task.WaitAsync(cancellationToken);
        }

        return await AnswerAsync(request);
    }

    private Task<HttpResponseMessage> AnswerAsync(HttpRequestMessage request)
    {
        Requests.Enqueue(request);
        var url = request.RequestUri!.AbsoluteUri;
        if (Broken.ContainsKey(url))
        {
            throw new InvalidOperationException("Something unexpected");
        }

        if (Redirects.TryGetValue(url, out var redirect))
        {
            var moved = new HttpResponseMessage((HttpStatusCode)redirect.Status);
            moved.Headers.Location = new Uri(redirect.Location);
            return Task.FromResult(moved);
        }

        if (!Files.TryGetValue(url, out var file))
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }

        var etag = ETag(file.Body);
        if (request.Headers.TryGetValues("If-None-Match", out var match) && match.Contains(etag))
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotModified));
        }

        HttpResponseMessage response;
        if (request.Headers.Range?.Ranges.SingleOrDefault() is { From: { } from } range)
        {
            var to = Math.Min(range.To ?? file.Body.Length - 1, file.Body.Length - 1);
            response = new HttpResponseMessage(HttpStatusCode.PartialContent) { Content = new ByteArrayContent(file.Body[(int)from..((int)to + 1)]) };
            response.Content.Headers.ContentRange = new ContentRangeHeaderValue(from, to, file.Body.Length);
        }
        else
        {
            response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(file.Body) };
        }

        response.Headers.ETag = new EntityTagHeaderValue(etag);
        response.Headers.AcceptRanges.Add("bytes");
        response.Content.Headers.ContentType = new MediaTypeHeaderValue(file.Type);
        return Task.FromResult(response);
    }
}

public sealed class PodcastTests : IDisposable
{
    private const string FeedUrl = "https://feeds.example.com/history";

    private readonly FlexarrApiFactory _factory = new();
    private readonly FakePodcastHost _host = new();
    private readonly WebApplicationFactory<Program> _server;

    public PodcastTests()
    {
        _server = _factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient<PodcastFetcher>().ConfigurePrimaryHttpMessageHandler(() => _host);
            services.AddHttpClient<PodcastDirectory>().ConfigurePrimaryHttpMessageHandler(() => _host);
            services.AddHttpClient<ImageCache>().ConfigurePrimaryHttpMessageHandler(() => _host);
            // These tests refresh a feed again straight away to see what changed.
            services.AddSingleton(new PodcastPace { RefreshAtMostEvery = TimeSpan.Zero });
        }));
        _host.Feed(FeedUrl, Feed(3));
        for (var i = 1; i <= 4; i++)
        {
            _host.Files[$"https://cdn.example.com/ep{i}.mp3"] = (Enumerable.Range(0, 1000).Select(b => (byte)(b + i)).ToArray(), "audio/mpeg");
        }
    }

    public void Dispose()
    {
        _server.Dispose();
        _factory.Dispose();
        _host.Dispose();
    }

    /// <summary>A feed of <paramref name="count"/> episodes a week apart, newest first, with a trailer before them all.</summary>
    private static string Feed(int count, string title = "The History Hour")
    {
        var items = new StringBuilder();
        for (var i = count; i >= 1; i--)
        {
            var date = new DateTime(2026, 9, 1, 9, 0, 0, DateTimeKind.Utc).AddDays(7 * i);
            items.Append(System.Globalization.CultureInfo.InvariantCulture, $"""
                <item><title>Episode {i}</title><guid>ep-{i}</guid><pubDate>{date:R}</pubDate>
                <description>&lt;p&gt;Notes for {i}&lt;/p&gt;</description>
                <enclosure url="https://cdn.example.com/ep{i}.mp3" length="1000" type="audio/mpeg"/><itunes:duration>40:00</itunes:duration></item>
                """);
        }

        return $"""
            <rss version="2.0" xmlns:itunes="http://www.itunes.com/dtds/podcast-1.0.dtd"><channel>
            <title>{title}</title><itunes:author>Jane Smith</itunes:author><itunes:image href="https://cdn.example.com/show.jpg"/>
            <itunes:category text="History"/>
            {items}
            <item><title>Trailer</title><guid>trailer</guid><pubDate>Mon, 01 Jun 2026 09:00:00 GMT</pubDate>
            <enclosure url="https://cdn.example.com/trailer.mp3" type="audio/mpeg"/><itunes:episodeType>trailer</itunes:episodeType></item>
            </channel></rss>
            """;
    }

    private HttpClient Client(string? profile = null)
    {
        var client = _server.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", FlexarrApiFactory.ApiKey);
        if (profile is not null)
        {
            client.DefaultRequestHeaders.Add("X-Flexarr-Profile", profile);
        }

        return client;
    }

    private static Uri Api(string path) => new($"/api/v1/{path}", UriKind.Relative);

    /// <summary>The built-in Podcasts library's folder (made on first start).</summary>
    private async Task<string> AddLibraryAsync()
    {
        var libraries = await GetAsync(Client(), "libraries?all=true");
        var podcasts = Assert.Single(libraries.EnumerateArray(), l => l.GetProperty("type").GetString() == "Podcasts");
        return podcasts.GetProperty("folders")[0].GetString()!;
    }

    private static async Task<JsonElement> AddPodcastAsync(HttpClient client, string url = FeedUrl)
    {
        var response = await client.PostAsJsonAsync(Api("podcasts"), new { feedUrl = url });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static async Task<JsonElement> GetAsync(HttpClient client, string path) => await client.GetFromJsonAsync<JsonElement>(Api(path));

    [Fact]
    public async Task Podcasts_AreBuiltIn_WithALibraryThatCantBeRemovedOrDoubled()
    {
        var client = Client();
        var status = await GetAsync(client, "podcasts/status");
        Assert.True(status.GetProperty("available").GetBoolean());

        var folder = await AddLibraryAsync();
        Assert.True(Directory.Exists(folder));
        var id = (await GetAsync(client, "libraries?all=true")).EnumerateArray().Single(l => l.GetProperty("type").GetString() == "Podcasts").GetProperty("id").GetString();
        Assert.Equal(HttpStatusCode.BadRequest, (await client.DeleteAsync(Api($"libraries/{id}"))).StatusCode);
        var second = await client.PostAsJsonAsync(Api("libraries"), new { name = "More podcasts", type = "Podcasts", folders = new[] { _factory.MediaDirectory } });
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);

        // Its folder can move (beside the rest of the media, say).
        var moved = Directory.CreateDirectory(Path.Combine(_factory.MediaDirectory, "Podcasts")).FullName;
        (await client.PutAsJsonAsync(Api($"libraries/{id}"), new { name = "Podcasts", type = "Podcasts", folders = new[] { moved } })).EnsureSuccessStatusCode();
        Assert.Equal(moved, await AddLibraryAsync());
    }

    [Fact]
    public async Task AddingAFeed_ThenSubscribing_ShowsItsEpisodesNewestFirst()
    {
        await AddLibraryAsync();
        var client = Client();

        var podcast = await AddPodcastAsync(client);
        var id = podcast.GetProperty("id").GetString();
        Assert.Equal("The History Hour", podcast.GetProperty("title").GetString());
        Assert.Equal("Jane Smith", podcast.GetProperty("author").GetString());
        Assert.Equal(4, podcast.GetProperty("episodeCount").GetInt32());
        Assert.Equal(JsonValueKind.Null, podcast.GetProperty("subscription").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, podcast.GetProperty("artwork").GetProperty("poster").ValueKind);
        Assert.Equal("History", podcast.GetProperty("categories")[0].GetString());

        // The same feed again is the same podcast.
        Assert.Equal(id, (await AddPodcastAsync(client)).GetProperty("id").GetString());
        Assert.Empty((await GetAsync(client, "podcasts")).EnumerateArray());

        var subscribed = await (await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEqual(JsonValueKind.Null, subscribed.GetProperty("subscription").ValueKind);
        Assert.Equal(id, Assert.Single((await GetAsync(client, "podcasts")).EnumerateArray()).GetProperty("id").GetString());

        var episodes = await GetAsync(client, $"podcasts/{id}/episodes");
        Assert.Equal(4, episodes.GetProperty("total").GetInt32());
        Assert.Equal(["Episode 3", "Episode 2", "Episode 1", "Trailer"], episodes.GetProperty("items").EnumerateArray().Select(e => e.GetProperty("title").GetString()));
        var newest = episodes.GetProperty("items")[0];
        Assert.Equal("Notes for 3", newest.GetProperty("overview").GetString());
        Assert.Equal(2400, newest.GetProperty("durationSeconds").GetDouble());
        Assert.Equal("The History Hour", newest.GetProperty("podcastTitle").GetString());

        var oldest = await GetAsync(client, $"podcasts/{id}/episodes?sort=oldest&limit=1");
        Assert.Equal("Trailer", oldest.GetProperty("items")[0].GetProperty("title").GetString());

        var fresh = await GetAsync(client, "podcasts/new");
        Assert.Equal("Episode 3", fresh[0].GetProperty("title").GetString());

        // Another profile follows nothing.
        var other = await (await client.PostAsJsonAsync(Api("profiles"), new { name = "Claire" })).Content.ReadFromJsonAsync<JsonElement>();
        var token = (await (await client.PostAsJsonAsync(Api($"profiles/{other.GetProperty("id").GetString()}/select"), new { })).Content.ReadFromJsonAsync<JsonElement>())
            .GetProperty("token").GetString();
        Assert.Empty((await GetAsync(Client(token), "podcasts")).EnumerateArray());
        // Nor is it told the feed's whole address, which for a private feed carries its key: only where it's from,
        // until it follows the podcast itself.
        Assert.Equal(FeedUrl, (await GetAsync(client, $"podcasts/{id}")).GetProperty("feedUrl").GetString());
        Assert.Equal("https://feeds.example.com/", (await GetAsync(Client(token), $"podcasts/{id}")).GetProperty("feedUrl").GetString());
        (await Client(token).PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { })).EnsureSuccessStatusCode();
        Assert.Equal(FeedUrl, (await GetAsync(Client(token), $"podcasts/{id}")).GetProperty("feedUrl").GetString());

        (await client.DeleteAsync(Api($"podcasts/{id}/subscription"))).EnsureSuccessStatusCode();
        Assert.Empty((await GetAsync(client, "podcasts")).EnumerateArray());
    }

    [Fact]
    public async Task Playing_RelaysTheHostsFile_WithRanges_AndResumes()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        var episode = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items")[0].GetProperty("id").GetString();

        var playback = await (await client.PostAsJsonAsync(Api("playback"), new { itemId = episode, profile = new { } })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("DirectPlay", playback.GetProperty("method").GetString());
        Assert.Equal(2400, playback.GetProperty("durationSeconds").GetDouble());
        Assert.Equal("The History Hour", playback.GetProperty("item").GetProperty("seriesTitle").GetString());

        var stream = new HttpRequestMessage(HttpMethod.Get, new Uri(playback.GetProperty("url").GetString()!, UriKind.Relative));
        stream.Headers.Range = new RangeHeaderValue(100, 199);
        var part = await _server.CreateClient().SendAsync(stream); // the session is the credential, as for players
        Assert.Equal(HttpStatusCode.PartialContent, part.StatusCode);
        Assert.Equal("audio/mpeg", part.Content.Headers.ContentType?.MediaType);
        Assert.Equal("bytes 100-199/1000", part.Content.Headers.ContentRange?.ToString());
        Assert.Equal(_host.Files["https://cdn.example.com/ep3.mp3"].Body[100..200], await part.Content.ReadAsByteArrayAsync());

        // Podcasts resume from wherever they were left once a little has been heard, however early.
        var sid = playback.GetProperty("sessionId").GetString();
        foreach (var position in new[] { 0, 20, 35 })
        {
            (await client.PostAsJsonAsync(Api($"playback/{sid}/progress"), new { positionSeconds = position })).EnsureSuccessStatusCode();
        }

        var listening = Assert.Single((await GetAsync(client, "podcasts/continue")).EnumerateArray());
        Assert.Equal(35, listening.GetProperty("userData").GetProperty("positionSeconds").GetDouble());
        var again = await (await client.PostAsJsonAsync(Api("playback"), new { itemId = episode, profile = new { } })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(35, again.GetProperty("startPositionSeconds").GetDouble());

        // Marking it unplayed forgets the place, so it leaves the listening list and starts from the top.
        (await client.PostAsJsonAsync(Api($"items/{episode}/watched"), new { watched = false })).EnsureSuccessStatusCode();
        Assert.Empty((await GetAsync(client, "podcasts/continue")).EnumerateArray());
        again = await (await client.PostAsJsonAsync(Api("playback"), new { itemId = episode, profile = new { } })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(0, again.GetProperty("startPositionSeconds").GetDouble());

        // Marking the show played marks every episode.
        (await client.PostAsJsonAsync(Api($"items/{id}/watched"), new { watched = true })).EnsureSuccessStatusCode();
        Assert.Equal(0, (await GetAsync(client, $"podcasts/{id}")).GetProperty("unplayedCount").GetInt32());
        Assert.Empty((await GetAsync(client, "podcasts/continue")).EnumerateArray());
    }

    [Fact]
    public async Task Streams_CanBeReadByACastReceiversPage_ButTheApiCant()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        var episode = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items")[0].GetProperty("id").GetString();
        var started = await client.PostAsJsonAsync(Api("playback"), new { itemId = episode, profile = new { } });
        var playback = await started.Content.ReadFromJsonAsync<JsonElement>();

        // A Chromecast's player is a web page on another origin: the stream (headerless, as it fetches it) says it may.
        var stream = new HttpRequestMessage(HttpMethod.Get, new Uri(playback.GetProperty("url").GetString()!, UriKind.Relative));
        stream.Headers.Add("Origin", "https://www.gstatic.com");
        var answer = await _server.CreateClient().SendAsync(stream);
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        Assert.Equal("*", Assert.Single(answer.Headers.GetValues("Access-Control-Allow-Origin")));

        // The API itself still doesn't.
        Assert.False(started.Headers.Contains("Access-Control-Allow-Origin"));
        var sid = playback.GetProperty("sessionId").GetString();
        var progress = await client.PostAsJsonAsync(Api($"playback/{sid}/progress"), new { positionSeconds = 12 });
        Assert.False(progress.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Refreshing_AFeedJustChecked_DoesntFetchItAgain()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        _server.Services.GetRequiredService<PodcastPace>().RefreshAtMostEvery = TimeSpan.FromHours(1);
        var asked = _host.Requests.Count;

        for (var i = 0; i < 5; i++)
        {
            (await client.PostAsync(Api($"podcasts/{id}/refresh"), null)).EnsureSuccessStatusCode();
        }

        Assert.Equal(asked, _host.Requests.Count);
    }

    [Fact]
    public void EachProfile_AddsOnlySoManyNewFeedsAnHour()
    {
        using var pace = new PodcastPace();
        for (var i = 0; i < PodcastPace.NewFeedsPerHour; i++)
        {
            Assert.True(pace.TryAdd("kid"));
        }

        Assert.False(pace.TryAdd("kid"));
        Assert.True(pace.TryAdd("owner"));
    }

    [Fact]
    public async Task Refreshing_AsksWhetherTheFeedChanged_AndAddsNewEpisodes()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();

        // Unchanged: the host says so (304) and nothing is read.
        (await client.PostAsync(Api($"podcasts/{id}/refresh"), null)).EnsureSuccessStatusCode();
        Assert.Contains(_host.Requests, r => r.Headers.Contains("If-None-Match"));

        _host.Feed(FeedUrl, Feed(4));
        var refreshed = await (await client.PostAsync(Api($"podcasts/{id}/refresh"), null)).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(5, refreshed.GetProperty("episodeCount").GetInt32());
        Assert.Equal("Episode 4", (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items")[0].GetProperty("title").GetString());

        // Moved for good: the new address is kept.
        const string moved = "https://new-host.example.com/history.xml";
        _host.Redirects[FeedUrl] = (301, moved);
        _host.Feed(moved, Feed(4, "The History Hour (new host)"));
        refreshed = await (await client.PostAsync(Api($"podcasts/{id}/refresh"), null)).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(moved, refreshed.GetProperty("feedUrl").GetString());
        Assert.Equal("The History Hour (new host)", refreshed.GetProperty("title").GetString());

        // A host that stops answering is noted, not fatal.
        _host.Files.TryRemove(moved, out _);
        refreshed = await (await client.PostAsync(Api($"podcasts/{id}/refresh"), null)).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("The feed isn’t there any more.", refreshed.GetProperty("error").GetString());
        Assert.Equal(5, refreshed.GetProperty("episodeCount").GetInt32());
    }

    [Fact]
    public async Task Refreshing_AFeedWhoseHostNeverSays304_SkipsTheEpisodesWhenItsBytesAreTheSame()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = Guid.Parse((await AddPodcastAsync(client)).GetProperty("id").GetString()!);

        // A host without ETags or dates: every refresh downloads the feed. An episode changed here (as if by the feed
        // earlier) shows whether the episodes were applied again.
        async Task ForgetValidatorsAndRenameAsync(string? title)
        {
            using var scope = _server.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<FlexarrDbContext>();
            await db.PodcastFeeds.ExecuteUpdateAsync(u => u.SetProperty(f => f.ETag, (string?)null).SetProperty(f => f.LastModified, (string?)null));
            if (title is not null)
            {
                await db.MediaItems.Where(i => i.ParentId == id && i.Title == "Episode 1").ExecuteUpdateAsync(u => u.SetProperty(i => i.Title, title));
            }
        }

        async Task<List<string>> TitlesAsync() => (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items").EnumerateArray()
            .Select(e => e.GetProperty("title").GetString()!).ToList();

        await ForgetValidatorsAndRenameAsync("Renamed");
        var before = _host.Requests.Count;
        var refreshed = await (await client.PostAsync(Api($"podcasts/{id}/refresh"), null)).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(_host.Requests.Skip(before), r => r.RequestUri!.AbsoluteUri == FeedUrl && !r.Headers.Contains("If-None-Match"));
        Assert.Equal(4, refreshed.GetProperty("episodeCount").GetInt32());
        Assert.Contains("Renamed", await TitlesAsync()); // the same bytes: not applied again

        // Different bytes: applied, the old episode put right and the new one added.
        _host.Feed(FeedUrl, Feed(4));
        await ForgetValidatorsAndRenameAsync(null);
        refreshed = await (await client.PostAsync(Api($"podcasts/{id}/refresh"), null)).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(5, refreshed.GetProperty("episodeCount").GetInt32());
        var titles = await TitlesAsync();
        Assert.DoesNotContain("Renamed", titles);
        Assert.Equal(["Episode 4", "Episode 3", "Episode 2", "Episode 1", "Trailer"], titles);
    }

    [Fact]
    public async Task AutoPlay_GoesOnToTheShowsNextEpisode_ThenTheNewestFromFollowedShows()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { });
        var episodes = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items").EnumerateArray()
            .ToDictionary(e => e.GetProperty("title").GetString()!, e => e.GetProperty("id").GetString()!);

        // After episode 1 comes episode 2 (the next one out), skipping one already heard.
        await client.PostAsJsonAsync(Api($"items/{episodes["Episode 2"]}/watched"), new { watched = true });
        Assert.Equal("Episode 3", (await GetAsync(client, $"podcasts/episodes/{episodes["Episode 1"]}/next")).GetProperty("title").GetString());

        // After the newest, the newest unplayed of the shows followed.
        Assert.Equal("Episode 1", (await GetAsync(client, $"podcasts/episodes/{episodes["Episode 3"]}/next")).GetProperty("title").GetString());

        // Nothing left: 204.
        await client.PostAsJsonAsync(Api($"items/{id}/watched"), new { watched = true });
        Assert.Equal(HttpStatusCode.NoContent, (await client.GetAsync(Api($"podcasts/episodes/{episodes["Episode 3"]}/next"))).StatusCode);
    }

    [Fact]
    public async Task Chapters_ComeFromTheChaptersFile_ElseFromTheTimesInTheNotes()
    {
        await AddLibraryAsync();
        var client = Client();
        const string url = "https://feeds.example.com/chapters";
        _host.Feed(url, """
            <rss version="2.0" xmlns:podcast="https://podcastindex.org/namespace/1.0"><channel><title>Chaptered</title>
            <item><title>From a file</title><guid>file</guid><pubDate>Mon, 07 Sep 2026 09:00:00 GMT</pubDate>
            <description>00:00 Not these
            10:00 Nor these</description>
            <enclosure url="https://cdn.example.com/ep1.mp3" type="audio/mpeg"/>
            <podcast:chapters url="https://cdn.example.com/ch.json" type="application/json+chapters"/></item>
            <item><title>From the notes</title><guid>notes</guid><pubDate>Mon, 14 Sep 2026 09:00:00 GMT</pubDate>
            <description>&lt;p&gt;Chapters:&lt;/p&gt;&lt;p&gt;00:00 Intro&lt;br&gt;03:50 The interview&lt;br&gt;52:50 Outro&lt;/p&gt;</description>
            <enclosure url="https://cdn.example.com/ep2.mp3" type="audio/mpeg"/></item>
            <item><title>Without</title><guid>none</guid><pubDate>Mon, 21 Sep 2026 09:00:00 GMT</pubDate>
            <description>Just talk.</description><enclosure url="https://cdn.example.com/ep3.mp3" type="audio/mpeg"/>
            <podcast:chapters url="https://cdn.example.com/missing.json" type="application/json+chapters"/></item>
            </channel></rss>
            """);
        _host.Json("https://cdn.example.com/ch.json", """{"version":"1.2.0","chapters":[{"startTime":0,"title":"Cold open"},{"startTime":95.5,"title":"Main story"}]}""");
        var id = (await AddPodcastAsync(client, url)).GetProperty("id").GetString();
        var episodes = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items").EnumerateArray()
            .ToDictionary(e => e.GetProperty("title").GetString()!, e => e.GetProperty("id").GetString()!);

        static IEnumerable<(double, string)> Read(JsonElement list) =>
            list.EnumerateArray().Select(c => (c.GetProperty("startSeconds").GetDouble(), c.GetProperty("title").GetString()!));

        Assert.Equal([(0, "Cold open"), (95.5, "Main story")], Read(await GetAsync(client, $"podcasts/episodes/{episodes["From a file"]}/chapters")));
        Assert.Equal([(0, "Intro"), (230, "The interview"), (3170, "Outro")], Read(await GetAsync(client, $"podcasts/episodes/{episodes["From the notes"]}/chapters")));
        // A chapters file that isn't there, and notes without times: none.
        Assert.Empty(Read(await GetAsync(client, $"podcasts/episodes/{episodes["Without"]}/chapters")));
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(Api($"podcasts/episodes/{Guid.NewGuid()}/chapters"))).StatusCode);
    }

    [Fact]
    public async Task AutoDownloads_AreTheNewestUnplayedEpisodes_OfShowsThatWantThem()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { });

        // On, keeping 3, at the usual speed, unless the profile says otherwise.
        var preferences = await GetAsync(client, "podcasts/preferences");
        Assert.True(preferences.GetProperty("autoDownload").GetBoolean());
        Assert.Equal(3, preferences.GetProperty("keepEpisodes").GetInt32());
        Assert.Equal(1, preferences.GetProperty("speed").GetDouble());
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Api("podcasts/preferences"), new { keepEpisodes = 0 })).StatusCode);
        var changed = await (await client.PutAsJsonAsync(Api("podcasts/preferences"), new { keepEpisodes = 2, speed = 1.5 })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((true, 2, 1.5), (changed.GetProperty("autoDownload").GetBoolean(), changed.GetProperty("keepEpisodes").GetInt32(), changed.GetProperty("speed").GetDouble()));
        var episodes = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items").EnumerateArray().ToList();

        var wanted = await GetAsync(client, "podcasts/auto-downloads");
        Assert.Equal([episodes[0].GetProperty("id").GetString(), episodes[1].GetProperty("id").GetString()],
            wanted.EnumerateArray().Select(w => w.GetProperty("episodeId").GetString()));

        // Played: the next one down takes its place. Never the trailer.
        await client.PostAsJsonAsync(Api($"items/{episodes[0].GetProperty("id").GetString()}/watched"), new { watched = true });
        await client.PutAsJsonAsync(Api("podcasts/preferences"), new { keepEpisodes = 10 });
        wanted = await GetAsync(client, "podcasts/auto-downloads");
        Assert.Equal(["Episode 2", "Episode 1"], wanted.EnumerateArray().Select(w => episodes.First(e => e.GetProperty("id").GetString() == w.GetProperty("episodeId").GetString()).GetProperty("title").GetString()));

        // A show heard in order keeps the next ones to hear instead.
        var serial = await (await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { oldestFirst = true })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(serial.GetProperty("subscription").GetProperty("oldestFirst").GetBoolean());
        await client.PutAsJsonAsync(Api("podcasts/preferences"), new { keepEpisodes = 1 });
        wanted = await GetAsync(client, "podcasts/auto-downloads");
        Assert.Equal(episodes.First(e => e.GetProperty("title").GetString() == "Episode 1").GetProperty("id").GetString(),
            Assert.Single(wanted.EnumerateArray()).GetProperty("episodeId").GetString());

        // Following it again (an empty body) leaves the order as it was.
        serial = await (await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(serial.GetProperty("subscription").GetProperty("oldestFirst").GetBoolean());

        await client.PutAsJsonAsync(Api("podcasts/preferences"), new { autoDownload = false });
        Assert.Empty((await GetAsync(client, "podcasts/auto-downloads")).EnumerateArray());
    }

    [Fact]
    public async Task UpNext_IsKeptOnTheServer_InOrder_AndAutoPlayFollowsIt()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        var episodes = (await GetAsync(client, $"podcasts/{id}/episodes?unplayed=false")).GetProperty("items").EnumerateArray()
            .ToDictionary(e => e.GetProperty("title").GetString()!, e => e.GetProperty("id").GetString()!);
        async Task<List<string?>> QueueAsync() => (await GetAsync(client, "podcasts/queue")).EnumerateArray().Select(e => e.GetProperty("title").GetString()).ToList();

        await client.PostAsJsonAsync(Api("podcasts/queue"), new { episodeId = episodes["Episode 1"] });
        await client.PostAsJsonAsync(Api("podcasts/queue"), new { episodeId = episodes["Episode 2"] });
        await client.PostAsJsonAsync(Api("podcasts/queue"), new { episodeId = episodes["Trailer"], next = true });
        Assert.Equal(["Trailer", "Episode 1", "Episode 2"], await QueueAsync());

        // After the newest episode comes what's up next, not the show's own next.
        Assert.Equal("Trailer", (await GetAsync(client, $"podcasts/episodes/{episodes["Episode 3"]}/next")).GetProperty("title").GetString());

        await client.PutAsJsonAsync(Api("podcasts/queue"), new { episodeIds = new[] { episodes["Episode 2"], episodes["Episode 1"] } });
        Assert.Equal(["Episode 2", "Episode 1"], await QueueAsync());

        // Starting one takes it out; a played one drops out; one can be removed.
        await client.PostAsJsonAsync(Api("playback"), new { itemId = episodes["Episode 2"], profile = new { } });
        Assert.Equal(["Episode 1"], await QueueAsync());
        await client.PostAsJsonAsync(Api("podcasts/queue"), new { episodeId = episodes["Episode 3"] });
        await client.PostAsJsonAsync(Api($"items/{episodes["Episode 1"]}/watched"), new { watched = true });
        Assert.Equal(["Episode 3"], await QueueAsync());
        (await client.DeleteAsync(Api($"podcasts/queue/{episodes["Episode 3"]}"))).EnsureSuccessStatusCode();
        Assert.Empty(await QueueAsync());
    }

    [Fact]
    public async Task Assistants_FindFollowedPodcasts_QueueThem_AndPlayTheNextToHearOnADevice()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { });
        var device = await (await client.PostAsJsonAsync(new Uri("/api/v1/session/device", UriKind.Relative), new { deviceName = "Kitchen iPhone" }))
            .Content.ReadFromJsonAsync<JsonElement>();

        var http = _server.CreateClient();
        var transport = new ModelContextProtocol.Client.HttpClientTransportOptions
        {
            Endpoint = new Uri(http.BaseAddress!, "/api/v1/mcp"),
            TransportMode = ModelContextProtocol.Client.HttpTransportMode.StreamableHttp,
            AdditionalHeaders = new Dictionary<string, string> { ["X-Api-Key"] = FlexarrApiFactory.ApiKey },
        };
        await using var mcp = await ModelContextProtocol.Client.McpClient.CreateAsync(new ModelContextProtocol.Client.HttpClientTransport(transport, http, ownsHttpClient: true));
        static JsonElement Result(ModelContextProtocol.Protocol.CallToolResult r) =>
            r.StructuredContent is { } s ? (s.TryGetProperty("result", out var inner) ? inner : s)
            : r.IsError == true ? throw new InvalidOperationException(Assert.IsType<ModelContextProtocol.Protocol.TextContentBlock>(Assert.Single(r.Content)).Text)
            : JsonDocument.Parse(Assert.IsType<ModelContextProtocol.Protocol.TextContentBlock>(Assert.Single(r.Content)).Text).RootElement;

        var shows = Result(await mcp.CallToolAsync("podcasts", new Dictionary<string, object?> { ["query"] = "history hour" }));
        var show = Assert.Single(shows.EnumerateArray());
        Assert.Equal(4, show.GetProperty("unplayedEpisodes").GetInt32());

        var fresh = Result(await mcp.CallToolAsync("new_podcast_episodes", new Dictionary<string, object?>()));
        Assert.Equal("Episode 3", fresh[0].GetProperty("title").GetString());

        var queued = await mcp.CallToolAsync("add_to_up_next", new Dictionary<string, object?> { ["id"] = fresh[1].GetProperty("id").GetString(), ["next"] = true });
        Assert.Contains("next in Up Next", Assert.IsType<ModelContextProtocol.Protocol.TextContentBlock>(Assert.Single(queued.Content)).Text, StringComparison.Ordinal);
        Assert.Equal("Episode 2", Result(await mcp.CallToolAsync("podcast_up_next", new Dictionary<string, object?>()))[0].GetProperty("title").GetString());

        var played = Result(await mcp.CallToolAsync("play_on_device", new Dictionary<string, object?>
        {
            ["deviceId"] = device.GetProperty("id").GetString(), ["itemId"] = id, ["fromBeginning"] = false,
        }));
        Assert.Equal("Episode 3", played.GetProperty("willPlay").GetProperty("title").GetString()); // the newest unplayed
        Assert.Contains("The History Hour: \"Episode 3\"", played.GetProperty("message").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnEpisodeTakenOffThePhone_IsNeverHandedBackToDownloadByItself()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { });
        var newest = (await GetAsync(client, "podcasts/auto-downloads"))[0].GetProperty("episodeId").GetString();

        var download = await (await client.PostAsJsonAsync(Api("offline"), new { itemId = newest, quality = "Original" })).Content.ReadFromJsonAsync<JsonElement>();
        (await client.DeleteAsync(Api($"offline/{download.GetProperty("id").GetString()}"))).EnsureSuccessStatusCode();

        Assert.DoesNotContain((await GetAsync(client, "podcasts/auto-downloads")).EnumerateArray(), w => w.GetProperty("episodeId").GetString() == newest);
        Assert.Empty((await GetAsync(client, "offline")).EnumerateArray());

        // Asked for by hand, it downloads again.
        var again = await (await client.PostAsJsonAsync(Api("offline"), new { itemId = newest, quality = "Original" })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEqual(download.GetProperty("id").GetString(), again.GetProperty("id").GetString());
        Assert.Equal("Queued", again.GetProperty("status").GetString());
    }

    [Fact]
    public async Task PlayedDownloads_AreTheDownloadedEpisodesSincePlayed()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        var episodes = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items").EnumerateArray().Select(e => e.GetProperty("id").GetString()).ToList();
        foreach (var episode in episodes.Take(2))
        {
            await client.PostAsJsonAsync(Api("offline"), new { itemId = episode, quality = "Original" });
        }

        Assert.Empty((await GetAsync(client, "podcasts/played-downloads")).EnumerateArray());

        // Played elsewhere, or marked played: downloaded ones are listed, others aren't.
        await client.PostAsJsonAsync(Api($"items/{episodes[0]}/watched"), new { watched = true });
        await client.PostAsJsonAsync(Api($"items/{episodes[2]}/watched"), new { watched = true });
        var played = await GetAsync(client, "podcasts/played-downloads");
        Assert.Equal(episodes[0], Assert.Single(played.EnumerateArray()).GetProperty("episodeId").GetString());

        // Taken off the phone: no longer listed. Downloaded again after it was played, to hear again: not listed either.
        var download = (await GetAsync(client, "offline")).EnumerateArray().First(d => d.GetProperty("itemId").GetString() == episodes[0]);
        (await client.DeleteAsync(Api($"offline/{download.GetProperty("id").GetString()}"))).EnsureSuccessStatusCode();
        Assert.Empty((await GetAsync(client, "podcasts/played-downloads")).EnumerateArray());
        await client.PostAsJsonAsync(Api("offline"), new { itemId = episodes[2], quality = "Original" });
        Assert.Empty((await GetAsync(client, "podcasts/played-downloads")).EnumerateArray());
    }

    [Fact]
    public async Task DownloadingAnEpisode_FetchesItIntoThePodcastsFolder_UntilThePhoneHasIt()
    {
        var folder = await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        var episode = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items")[0].GetProperty("id").GetString();

        var option = Assert.Single((await GetAsync(client, $"items/{episode}/download-options")).EnumerateArray());
        Assert.Equal(1000, option.GetProperty("estimatedBytes").GetInt64());

        var created = await (await client.PostAsJsonAsync(Api("offline"), new { itemId = episode, quality = "Medium" })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Original", created.GetProperty("quality").GetString());
        var downloadId = created.GetProperty("id").GetString()!;
        JsonElement ready = default;
        for (var i = 0; i < 50; i++)
        {
            await _server.Services.GetRequiredService<Flexarr.Api.Downloads.DownloadPreparer>().RunOnceAsync(CancellationToken.None);
            ready = await GetAsync(client, $"offline/{downloadId}");
            if (ready.GetProperty("status").GetString() is "Ready" or "Failed")
            {
                break;
            }
        }

        Assert.Equal("Ready", ready.GetProperty("status").GetString());
        Assert.Equal($"{Guid.Parse(downloadId):N}.mp3", ready.GetProperty("fileName").GetString());
        Assert.Equal(2400, ready.GetProperty("durationSeconds").GetDouble());
        var kept = Assert.Single(Directory.GetFiles(Path.Combine(folder, "The History Hour")));

        var file = await client.GetAsync(Api($"offline/{downloadId}/file"));
        Assert.Equal("audio/mpeg", file.Content.Headers.ContentType?.MediaType);
        Assert.Equal(_host.Files["https://cdn.example.com/ep3.mp3"].Body, await file.Content.ReadAsByteArrayAsync());

        (await client.PostAsync(Api($"offline/{downloadId}/received"), null)).EnsureSuccessStatusCode();
        Assert.False(File.Exists(kept));
    }

    /// <summary>Queues a download of the newest episode, the one at ep3.mp3, and gives its id.</summary>
    private async Task<string> QueueNewestAsync(HttpClient client)
    {
        await AddLibraryAsync();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        var episode = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items")[0].GetProperty("id").GetString();
        var created = await (await client.PostAsJsonAsync(Api("offline"), new { itemId = episode, quality = "Original" })).Content.ReadFromJsonAsync<JsonElement>();
        return created.GetProperty("id").GetString()!;
    }

    /// <summary>A device signed in to the main profile, with its own sign-in.</summary>
    private async Task<HttpClient> DeviceAsync(string name)
    {
        var response = await Client().PostAsJsonAsync(Api("session/device"), new { deviceName = name });
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var client = _server.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", body.GetProperty("token").GetString()!);
        return client;
    }

    [Fact]
    public async Task APhoneAndATablet_SharingADownload_EachGetTheFile_ThenItGoes()
    {
        var phone = await DeviceAsync("Phone");
        var tablet = await DeviceAsync("Tablet");
        var downloadId = await QueueNewestAsync(phone);
        var episode = (await GetAsync(phone, $"offline/{downloadId}")).GetProperty("itemId").GetString();
        var shared = await (await tablet.PostAsJsonAsync(Api("offline"), new { itemId = episode, quality = "Original" })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(downloadId, shared.GetProperty("id").GetString());
        await _server.Services.GetRequiredService<Flexarr.Api.Downloads.DownloadPreparer>().RunOnceAsync(CancellationToken.None);
        Assert.Equal("Ready", (await GetAsync(phone, $"offline/{downloadId}")).GetProperty("status").GetString());

        // The phone has it first: the tablet can still fetch it.
        (await phone.PostAsync(Api($"offline/{downloadId}/received"), null)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, (await tablet.GetAsync(Api($"offline/{downloadId}/file"))).StatusCode);

        // Once the tablet has it too, the server's copy goes.
        (await tablet.PostAsync(Api($"offline/{downloadId}/received"), null)).EnsureSuccessStatusCode();
        Assert.Equal("Received", (await GetAsync(tablet, $"offline/{downloadId}")).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, (await tablet.GetAsync(Api($"offline/{downloadId}/file"))).StatusCode);
    }

    [Fact]
    public async Task OneDeviceTakingASharedDownloadOff_LeavesItForTheOther_UnlessItWasByHand()
    {
        var phone = await DeviceAsync("Phone");
        var tablet = await DeviceAsync("Tablet");
        var downloadId = await QueueNewestAsync(phone);
        var episode = (await GetAsync(phone, $"offline/{downloadId}")).GetProperty("itemId").GetString();
        await tablet.PostAsJsonAsync(Api("offline"), new { itemId = episode, quality = "Original" });

        // The phone's app took it off by itself (keeping only the newest, say): the tablet's is still coming.
        (await phone.DeleteAsync(Api($"offline/{downloadId}?byHand=false"))).EnsureSuccessStatusCode();
        Assert.Equal("Queued", (await GetAsync(tablet, $"offline/{downloadId}")).GetProperty("status").GetString());

        // Taken off by hand: remembered for the profile, whoever else wanted it.
        (await phone.PostAsJsonAsync(Api("offline"), new { itemId = episode, quality = "Original" })).EnsureSuccessStatusCode();
        (await phone.DeleteAsync(Api($"offline/{downloadId}"))).EnsureSuccessStatusCode();
        Assert.Empty((await GetAsync(tablet, "offline")).EnumerateArray());
    }

    [Fact]
    public async Task AnEpisodeTheAppTookOffByItself_IsHandedBackLater()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { });
        var newest = (await GetAsync(client, "podcasts/auto-downloads"))[0].GetProperty("episodeId").GetString();
        var download = await (await client.PostAsJsonAsync(Api("offline"), new { itemId = newest, quality = "Original" })).Content.ReadFromJsonAsync<JsonElement>();

        // Signing out, trying again, keeping only the newest few: not a choice to remember.
        (await client.DeleteAsync(Api($"offline/{download.GetProperty("id").GetString()}?byHand=false"))).EnsureSuccessStatusCode();

        Assert.Contains((await GetAsync(client, "podcasts/auto-downloads")).EnumerateArray(), w => w.GetProperty("episodeId").GetString() == newest);
        Assert.Empty((await GetAsync(client, "offline")).EnumerateArray());
    }

    [Fact]
    public async Task AnEpisodeWhoseFetchThrows_EndsAsFailed_NotGettingReadyForever()
    {
        var client = Client();
        _host.Broken["https://cdn.example.com/ep3.mp3"] = true;
        var downloadId = await QueueNewestAsync(client);

        await _server.Services.GetRequiredService<Flexarr.Api.Downloads.DownloadPreparer>().RunOnceAsync(CancellationToken.None);

        var failed = await GetAsync(client, $"offline/{downloadId}");
        Assert.Equal("Failed", failed.GetProperty("status").GetString());
        Assert.Equal("The episode couldn't be fetched.", failed.GetProperty("error").GetString());
    }

    [Fact]
    public async Task AHostThatNeverAnswers_GivesUp_AndFreesThePreparer()
    {
        var client = Client();
        _host.Gates["https://cdn.example.com/ep3.mp3"] = new TaskCompletionSource(); // never opens
        var downloadId = await QueueNewestAsync(client);
        var preparer = _server.Services.GetRequiredService<Flexarr.Api.Downloads.DownloadPreparer>();
        preparer.PodcastStall = TimeSpan.FromMilliseconds(300);

        await preparer.RunOnceAsync(CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(20));

        var failed = await GetAsync(client, $"offline/{downloadId}");
        Assert.Equal("Failed", failed.GetProperty("status").GetString());
        Assert.Equal("The podcast's host stopped answering.", failed.GetProperty("error").GetString());
    }

    [Fact]
    public async Task AnEpisodeTakenOffThePhoneWhileItsFetched_StaysRemoved()
    {
        var client = Client();
        var gate = new TaskCompletionSource();
        _host.Gates["https://cdn.example.com/ep3.mp3"] = gate;
        var downloadId = await QueueNewestAsync(client);
        var round = _server.Services.GetRequiredService<Flexarr.Api.Downloads.DownloadPreparer>().RunOnceAsync(CancellationToken.None);
        for (var i = 0; i < 100 && (await GetAsync(client, $"offline/{downloadId}")).GetProperty("status").GetString() != "Preparing"; i++)
        {
            await Task.Delay(50);
        }

        (await client.DeleteAsync(Api($"offline/{downloadId}"))).EnsureSuccessStatusCode();
        gate.SetResult();
        await round.WaitAsync(TimeSpan.FromSeconds(20));

        // Not made Ready behind the phone's back, nor marked failed: still taken off by hand, so never handed back.
        using var scope = _server.Services.CreateScope();
        var row = await scope.ServiceProvider.GetRequiredService<FlexarrDbContext>().Downloads.IgnoreQueryFilters().SingleAsync(d => d.Id == Guid.Parse(downloadId));
        Assert.Equal(Flexarr.Core.Media.DownloadStatus.Removed, row.Status);
        Assert.Null(row.FilePath);
    }

    [Fact]
    public async Task AnEpisodeThatWouldLeaveTheDriveWithoutRoomToSpare_IsntFetched_AndSaysWhy()
    {
        var folder = await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        var episode = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items")[0].GetProperty("id").GetString();
        var preparer = _server.Services.GetRequiredService<Flexarr.Api.Downloads.DownloadPreparer>();
        var asked = new List<string>();
        preparer.FreeBytes = drive =>
        {
            asked.Add(drive);
            return Flexarr.Api.Downloads.DownloadPreparer.SpareBytes + 999; // room to spare, but not after this episode's 1,000 bytes
        };

        var created = await (await client.PostAsJsonAsync(Api("offline"), new { itemId = episode, quality = "Original" })).Content.ReadFromJsonAsync<JsonElement>();
        var downloadId = created.GetProperty("id").GetString()!;
        await preparer.RunOnceAsync(CancellationToken.None);
        var refused = await GetAsync(client, $"offline/{downloadId}");

        Assert.Equal("Failed", refused.GetProperty("status").GetString());
        Assert.Contains("short of space", refused.GetProperty("error").GetString(), StringComparison.Ordinal);
        // Asked of the drive the episode would be kept on, and nothing was fetched onto it.
        Assert.Equal(Path.Combine(folder, "The History Hour"), Assert.Single(asked));
        Assert.Empty(Directory.GetFiles(Path.Combine(folder, "The History Hour")));
    }

    [Fact]
    public async Task WhenFfmpegIsInstalled_AnEpisodeThatsReallyAPlaylistOfTheServersFiles_IsRefused_AndASoundFileIsConverted()
    {
        if (!await HasFfmpegAsync())
        {
            return;
        }

        // A track on the server's disks, and a feed whose first episode is a playlist naming it; its second is honest FLAC.
        var track = Path.Combine(_factory.MediaDirectory, "private.flac");
        await RunFfmpegAsync("-v", "error", "-f", "lavfi", "-i", "sine=frequency=440", "-t", "2", track);
        _host.Files["https://cdn.example.com/stolen.m3u8"] = (Encoding.UTF8.GetBytes(
            $"#EXTM3U\n#EXT-X-VERSION:3\n#EXT-X-TARGETDURATION:10\n#EXT-X-MEDIA-SEQUENCE:0\n#EXTINF:2.0,\n{track}\n#EXT-X-ENDLIST\n"), "application/vnd.apple.mpegurl");
        _host.Files["https://cdn.example.com/honest.flac"] = (await File.ReadAllBytesAsync(track), "audio/flac");
        _host.Feed("https://feeds.example.com/sly", """
            <rss version="2.0"><channel><title>Sly</title>
            <item><title>Stolen</title><guid>stolen</guid><pubDate>Tue, 08 Sep 2026 09:00:00 GMT</pubDate>
            <enclosure url="https://cdn.example.com/stolen.m3u8" length="100" type="audio/ogg"/></item>
            <item><title>Honest</title><guid>honest</guid><pubDate>Tue, 01 Sep 2026 09:00:00 GMT</pubDate>
            <enclosure url="https://cdn.example.com/honest.flac" length="100" type="audio/flac"/></item>
            </channel></rss>
            """);
        var folder = await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client, "https://feeds.example.com/sly")).GetProperty("id").GetString();
        var episodes = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items").EnumerateArray()
            .ToDictionary(e => e.GetProperty("title").GetString()!, e => e.GetProperty("id").GetString());
        var preparer = _server.Services.GetRequiredService<Flexarr.Api.Downloads.DownloadPreparer>();

        async Task<JsonElement> DownloadAsync(string title)
        {
            var created = await (await client.PostAsJsonAsync(Api("offline"), new { itemId = episodes[title], quality = "Original" })).Content.ReadFromJsonAsync<JsonElement>();
            await preparer.RunOnceAsync(CancellationToken.None);
            return await GetAsync(client, $"offline/{created.GetProperty("id").GetString()}");
        }

        var stolen = await DownloadAsync("Stolen");
        Assert.Equal("Failed", stolen.GetProperty("status").GetString());
        Assert.Empty(Directory.GetFiles(Path.Combine(folder, "Sly")));

        var honest = await DownloadAsync("Honest");
        Assert.Equal("Ready", honest.GetProperty("status").GetString());
        Assert.EndsWith(".m4a", honest.GetProperty("fileName").GetString(), StringComparison.Ordinal);
    }

    private static async Task<bool> HasFfmpegAsync()
    {
        try
        {
            await RunFfmpegAsync("-version");
            return true;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return false;
        }
    }

    private static async Task RunFfmpegAsync(params string[] args)
    {
        var start = new System.Diagnostics.ProcessStartInfo("ffmpeg") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (var arg in args)
        {
            start.ArgumentList.Add(arg);
        }

        using var process = System.Diagnostics.Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        await output;
        Assert.True(process.ExitCode == 0, $"ffmpeg failed: {await errors}");
    }

    [Fact]
    public async Task OpmlImport_SubscribesToEachFeed_AndExportGivesThemBack()
    {
        await AddLibraryAsync();
        _host.Feed("https://feeds.example.com/other", Feed(1, "Another Show"));
        var client = Client();
        const string opml = """
            <?xml version="1.0"?><opml version="1.0"><head><title>Pocket Casts Feeds</title></head><body>
            <outline text="feeds">
              <outline type="rss" text="History" xmlUrl="https://feeds.example.com/history"/>
              <outline type="rss" text="Other" xmlUrl="https://feeds.example.com/other"/>
              <outline type="rss" text="Gone" xmlUrl="https://feeds.example.com/gone"/>
            </outline></body></opml>
            """;

        var imported = await (await client.PostAsync(Api("podcasts/opml"), new StringContent(opml, Encoding.UTF8, "text/x-opml")))
            .Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2, imported.GetProperty("added").GetInt32());
        Assert.Equal("https://feeds.example.com/gone", Assert.Single(imported.GetProperty("failed").EnumerateArray()).GetString());
        Assert.Equal(2, (await GetAsync(client, "podcasts")).GetArrayLength());

        var exported = await client.GetStringAsync(Api("podcasts/opml"));
        Assert.Contains("xmlUrl=\"https://feeds.example.com/history\"", exported, StringComparison.Ordinal);
        Assert.Contains("xmlUrl=\"https://feeds.example.com/other\"", exported, StringComparison.Ordinal);

        var invalid = await client.PostAsync(Api("podcasts/opml"), new StringContent("<html/>", Encoding.UTF8, "text/xml"));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    [Fact]
    public void AnOpmlFileOfOutlinesInsideOutlinesWithoutEnd_IsRefused_ButFoldersInsideFoldersAreFine()
    {
        static List<string> Read(int depth) => Flexarr.Api.Podcasts.Opml.FeedUrls(new MemoryStream(Encoding.UTF8.GetBytes(
            "<opml version=\"2.0\"><body>" + string.Concat(Enumerable.Repeat("<outline text=\"f\">", depth))
            + "<outline type=\"rss\" xmlUrl=\"https://feeds.example.com/deep\"/>" + string.Concat(Enumerable.Repeat("</outline>", depth)) + "</body></opml>")));

        Assert.Equal(["https://feeds.example.com/deep"], Read(20));
        Assert.Throws<FormatException>(() => Read(20_000));
    }

    [Fact]
    public async Task Search_ComesFromApple_MarkingWhatsAlreadyFollowed()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        await client.PutAsJsonAsync(Api($"podcasts/{id}/subscription"), new { });
        await client.PutAsJsonAsync(Api("settings"), new { podcasts = new { country = "gb" } });
        await Task.Delay(500); // config.json is reloaded

        _host.Json("https://itunes.apple.com/search?media=podcast&entity=podcast&limit=40&country=gb&term=history", """
            {"resultCount":2,"results":[
              {"kind":"podcast","collectionId":1,"collectionName":"The History Hour","artistName":"Jane Smith","feedUrl":"https://feeds.example.com/history",
               "artworkUrl600":"https://is1-ssl.mzstatic.com/image/thumb/Podcasts1/v4/aa/show.jpg/600x600bb.jpg","primaryGenreName":"History","trackCount":3},
              {"kind":"podcast","collectionId":2,"collectionName":"Other History","artistName":"Someone","feedUrl":"https://feeds.example.com/other2",
               "collectionExplicitness":"explicit"}]}
            """);
        var results = (await GetAsync(client, "podcasts/search?q=history")).EnumerateArray().ToList();
        Assert.Equal(2, results.Count);
        Assert.Equal(id, results[0].GetProperty("podcastId").GetString());
        Assert.True(results[0].GetProperty("subscribed").GetBoolean());
        Assert.StartsWith("/api/v1/images/remote?url=", results[0].GetProperty("artwork").GetString(), StringComparison.Ordinal);
        Assert.False(results[1].GetProperty("subscribed").GetBoolean());
        Assert.True(results[1].GetProperty("explicit").GetBoolean());

        // The library's own search leaves podcasts to this one.
        var library = await GetAsync(client, "search?q=history");
        Assert.DoesNotContain(library.EnumerateObject().SelectMany(p => p.Value.ValueKind == JsonValueKind.Array ? p.Value.EnumerateArray() : []),
            i => i.TryGetProperty("kind", out var kind) && kind.GetString() == "Podcast");
    }

    [Fact]
    public async Task TheChartsCountry_IsASetting()
    {
        var client = Client();
        var bad = await client.PutAsJsonAsync(Api("settings"), new { podcasts = new { country = "xx" } });
        Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);

        var saved = await (await client.PutAsJsonAsync(Api("settings"), new { podcasts = new { country = "UK" } })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("gb", saved.GetProperty("podcasts").GetProperty("country").GetString());
        Assert.Equal("gb", (await GetAsync(client, "podcasts/status")).GetProperty("country").GetString());
        Assert.Contains((await GetAsync(client, "podcasts/countries")).EnumerateArray(), c => c.GetProperty("code").GetString() == "us");

        // A country Apple has no charts for can still be the server's, and Browse shows the United States' instead.
        var iceland = await (await client.PutAsJsonAsync(Api("settings"), new { podcasts = new { country = "is" } })).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(("is", "is"), (iceland.GetProperty("podcasts").GetProperty("country").GetString(), iceland.GetProperty("podcasts").GetProperty("resolvedCountry").GetString()));
        Assert.Equal("us", (await GetAsync(client, "podcasts/status")).GetProperty("country").GetString());
    }

    [Fact]
    public async Task APodcastNobodyFollows_IsClearedOutAfterAMonth()
    {
        await AddLibraryAsync();
        var client = Client();
        var kept = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        _host.Feed("https://feeds.example.com/other", Feed(1, "Another Show"));
        var dropped = (await AddPodcastAsync(client, "https://feeds.example.com/other")).GetProperty("id").GetString();
        await client.PutAsJsonAsync(Api($"podcasts/{kept}/subscription"), new { });

        using (var scope = _server.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FlexarrDbContext>();
            await db.MediaItems.Where(i => i.Kind == Core.Media.MediaKind.Podcast)
                .ExecuteUpdateAsync(u => u.SetProperty(i => i.AddedAt, DateTime.UtcNow.AddDays(-40)));
        }

        var worker = ActivatorUtilities.CreateInstance<PodcastRefreshWorker>(_server.Services);
        await worker.RunOnceAsync(CancellationToken.None);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(Api($"podcasts/{kept}"))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(Api($"podcasts/{dropped}"))).StatusCode);
    }

    [Fact]
    public async Task AFeedThatFailsUnexpectedly_BacksOff_AndTheOthersStillRefresh()
    {
        await AddLibraryAsync();
        var client = Client();
        var broken = (await AddPodcastAsync(client)).GetProperty("id").GetString()!;
        _host.Feed("https://feeds.example.com/other", Feed(1, "Another Show"));
        var fine = (await AddPodcastAsync(client, "https://feeds.example.com/other")).GetProperty("id").GetString()!;
        await client.PutAsJsonAsync(Api($"podcasts/{broken}/subscription"), new { });
        await client.PutAsJsonAsync(Api($"podcasts/{fine}/subscription"), new { });
        using (var scope = _server.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FlexarrDbContext>();
            await db.PodcastFeeds.ExecuteUpdateAsync(u => u.SetProperty(f => f.NextCheckAt, DateTime.UtcNow.AddMinutes(-5)));
            // The broken one is first in line.
            await db.PodcastFeeds.Where(f => f.MediaItemId == Guid.Parse(broken)).ExecuteUpdateAsync(u => u.SetProperty(f => f.NextCheckAt, DateTime.UtcNow.AddMinutes(-10)));
        }

        _host.Broken[FeedUrl] = true;
        var worker = ActivatorUtilities.CreateInstance<PodcastRefreshWorker>(_server.Services);
        await worker.RunOnceAsync(CancellationToken.None);

        using (var scope = _server.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FlexarrDbContext>();
            var feeds = await db.PodcastFeeds.AsNoTracking().ToDictionaryAsync(f => f.MediaItemId);
            Assert.Equal(1, feeds[Guid.Parse(broken)].Failures);
            Assert.True(feeds[Guid.Parse(broken)].NextCheckAt > DateTime.UtcNow);
            Assert.True(feeds[Guid.Parse(fine)].NextCheckAt > DateTime.UtcNow);
        }
    }

    [Fact]
    public async Task Seeking_GoesStraightToWhereTheRedirectsLed_UntilThatStopsWorking()
    {
        await AddLibraryAsync();
        var client = Client();
        var id = (await AddPodcastAsync(client)).GetProperty("id").GetString();
        var episode = (await GetAsync(client, $"podcasts/{id}/episodes")).GetProperty("items")[0].GetProperty("id").GetString();
        var sound = _host.Files["https://cdn.example.com/ep3.mp3"];
        _host.Files.TryRemove("https://cdn.example.com/ep3.mp3", out _);
        _host.Redirects["https://cdn.example.com/ep3.mp3"] = (302, "https://tracker.example.com/ep3.mp3");
        _host.Redirects["https://tracker.example.com/ep3.mp3"] = (302, "https://signed.example.com/ep3.mp3?sig=1");
        _host.Files["https://signed.example.com/ep3.mp3?sig=1"] = sound;

        var playback = await (await client.PostAsJsonAsync(Api("playback"), new { itemId = episode, profile = new { } })).Content.ReadFromJsonAsync<JsonElement>();
        var url = new Uri(playback.GetProperty("url").GetString()!, UriKind.Relative);
        var player = _server.CreateClient();
        Assert.Equal(sound.Body, await player.GetByteArrayAsync(url));

        while (_host.Requests.TryDequeue(out _))
        {
        }

        Assert.Equal(sound.Body, await player.GetByteArrayAsync(url));
        Assert.Equal("https://signed.example.com/ep3.mp3?sig=1", Assert.Single(_host.Requests).RequestUri!.AbsoluteUri);

        // The signed link ran out: back through the redirects to a new one.
        _host.Files.TryRemove("https://signed.example.com/ep3.mp3?sig=1", out _);
        _host.Redirects["https://tracker.example.com/ep3.mp3"] = (302, "https://signed.example.com/ep3.mp3?sig=2");
        _host.Files["https://signed.example.com/ep3.mp3?sig=2"] = sound;
        Assert.Equal(sound.Body, await player.GetByteArrayAsync(url));
    }

    [Theory]
    [InlineData("8.8.8.8", true)]
    [InlineData("2606:4700::1111", true)]
    [InlineData("127.0.0.1", false)]
    [InlineData("10.1.2.3", false)]
    [InlineData("172.20.0.5", false)]
    [InlineData("192.168.1.50", false)]
    [InlineData("100.101.102.103", false)] // a tailnet
    [InlineData("169.254.169.254", false)] // cloud metadata
    [InlineData("::1", false)]
    [InlineData("fd7a:115c:a1e0::1", false)]
    [InlineData("::ffff:192.168.1.1", false)]
    [InlineData("0.0.0.0", false)]
    [InlineData("64:ff9b::c0a8:101", false)] // NAT64 to 192.168.1.1
    [InlineData("64:ff9b::808:808", true)] // NAT64 to 8.8.8.8
    [InlineData("2002:c0a8:101::1", false)] // 6to4 from 192.168.1.1
    [InlineData("::c0a8:101", false)] // IPv4-compatible
    [InlineData("2001:0:4136:e378::1", false)] // Teredo
    [InlineData("fec0::1", false)] // the old site-local range
    public void OnlyTheInternet_IsFetchedFrom(string address, bool allowed) =>
        Assert.Equal(allowed, PodcastFetcher.IsPublic(IPAddress.Parse(address)));

    [Theory]
    [InlineData("2a02:c7c:1234:5600::1", true)] // the router's address on the internet's ranges
    [InlineData("2a02:c7c:1234:5600:abcd::9", true)]
    [InlineData("2a02:c7c:1234:5601::1", false)]
    [InlineData("192.168.1.20", true)]
    [InlineData("::ffff:192.168.1.20", true)]
    [InlineData("8.8.8.8", false)]
    public void TheNetworksThisMachineIsOn_AreHome(string address, bool home)
    {
        IReadOnlyList<IPNetwork> attached = [IPNetwork.Parse("2a02:c7c:1234:5600::/64"), IPNetwork.Parse("192.168.1.0/24")];
        Assert.Equal(home, PodcastFetcher.OnNetwork(IPAddress.Parse(address), attached));
    }

    [Fact]
    public void ThisMachinesOwnAddresses_AreOnItsNetworks()
    {
        var attached = PodcastFetcher.AttachedNetworks();
        var own = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
            .SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Where(u => !IPAddress.IsLoopback(u.Address) && u.PrefixLength >= (u.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork ? 16 : 32))
            .Select(u => u.Address);
        Assert.All(own, a => Assert.True(PodcastFetcher.OnNetwork(a, attached), a.ToString()));
        Assert.DoesNotContain(attached, n => n.Contains(IPAddress.Parse("8.8.8.8")) || n.Contains(IPAddress.Parse("2606:4700::1111")));
    }

    [Fact]
    public async Task Artwork_ReachesTheHomeNetwork_OnlyFromAConfiguredServer()
    {
        // Something listening on this machine: a feed's artwork mayn't reach it, a configured Lidarr's may.
        using var listener = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        using var client = new HttpClient(PodcastFetcher.CreateArtworkHandler()) { Timeout = TimeSpan.FromSeconds(5) };

        var refused = await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync(new Uri($"http://127.0.0.1:{port}/poster.jpg")));
        Assert.Contains("isn't on the internet", refused.Message, StringComparison.Ordinal);

        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri($"http://127.0.0.1:{port}/api/v1/MediaCover/1/poster.jpg"));
        request.Options.Set(Flexarr.Metadata.ImageCache.FromConfiguredServer, true);
        _ = client.SendAsync(request);
        using var accepted = await listener.AcceptTcpClientAsync().WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(accepted.Connected);
    }
}
