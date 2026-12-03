using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Flexarr.Api.Endpoints;
using Flexarr.Core.Data;
using Flexarr.Core.Libraries;
using Flexarr.Core.Media;
using Flexarr.Core.Paths;
using Flexarr.Integrations.Arr;
using Microsoft.Extensions.DependencyInjection;

namespace Flexarr.Api.Tests;

public class RequestDestinationTests(FlexarrApiFactory factory) : IClassFixture<FlexarrApiFactory>
{
    private static readonly PathMapping[] Docker = [new() { From = "/data", To = "/Volumes/Media/data" }];

    private static Library Library(string name, LibraryType type, params string[] folders) =>
        new() { Name = name, Type = type, Folders = folders.Select(f => new LibraryFolder { Path = f }).ToList() };

    private static SeerrServer Sonarr(int id, bool isDefault, string active, params string[] roots) =>
        new(MediaKind.Series, new SeerrService(id, "sonarr", false, isDefault, active), roots.Select(r => new SeerrRootFolder(r)).ToList());

    [Fact]
    public void TwoTvLibraries_InOneSonarrsTwoRootFolders_AreBothDestinations_AndTheActiveOneIsTheDefault()
    {
        var dans = Library("TV Shows", LibraryType.TvShows, "/Volumes/Media/data/tv");
        var claires = Library("Claire’s Shows", LibraryType.TvShows, "/Volumes/Media/data/claire-shows");
        var films = Library("Movies", LibraryType.Movies, "/Volumes/Media/data/movies");
        var radarr = new SeerrServer(MediaKind.Movie, new SeerrService(0, "radarr", false, true, "/data/movies"), [new SeerrRootFolder("/data/movies")]);

        var destinations = RequestDestinations.Match([Sonarr(0, true, "/data/tv", "/data/tv/", "/data/claire-shows"), radarr], Docker, [dans, claires, films]);

        Assert.Collection(destinations,
            d => Assert.Equal((dans.Id, MediaKind.Series, true, "/data/tv/"), (d.LibraryId, d.Kind, d.IsDefault, d.To.RootFolder)),
            d => Assert.Equal((claires.Id, MediaKind.Series, false, "/data/claire-shows"), (d.LibraryId, d.Kind, d.IsDefault, d.To.RootFolder)),
            d => Assert.Equal((films.Id, MediaKind.Movie, true), (d.LibraryId, d.Kind, d.IsDefault)));
    }

    [Fact]
    public void LibrariesSeerrCantAddTo_AndRecordings_AreLeftOut()
    {
        var elsewhere = Library("Old TV", LibraryType.TvShows, "/Volumes/Other/tv");
        var recordings = Library(RecordingsLibrary.Name, LibraryType.TvShows, "/Volumes/Media/data/tv/DVR");
        var films = Library("Movies", LibraryType.Movies, "/Volumes/Media/data/tv"); // a film library can't take Sonarr's folder

        Assert.Empty(RequestDestinations.Match([Sonarr(0, true, "/data/tv", "/data/tv", "/data/tv/DVR")], Docker, [elsewhere, recordings, films]));
    }

    [Fact]
    public void AFolderTwoSonarrsShare_GoesToTheDefaultOne()
    {
        var shows = Library("TV Shows", LibraryType.TvShows, "/Volumes/Media/data/tv");

        var destination = Assert.Single(RequestDestinations.Match([Sonarr(3, false, "/data/tv", "/data/tv"), Sonarr(1, true, "/data/anime", "/data/tv")], Docker, [shows]));

        Assert.Equal(1, destination.To.ServerId);
        Assert.False(destination.IsDefault); // that server adds to /data/anime unless told otherwise
    }

    private static RequestDestination Shows(string root, bool isDefault) =>
        new(Guid.NewGuid(), root, MediaKind.Series, new SeerrDestination(0, root), isDefault);

    [Fact]
    public void WithSeerrsDefaultHidden_ARequestGoesToTheOneLibraryTheProfileSees()
    {
        // Claire sees only her own shows library; Seerr's default TV library is hidden from her.
        var claires = Shows("/data/claire-shows", isDefault: false);

        Assert.Equal("/data/claire-shows", RequestDestinations.Choose([claires], MediaKind.Series, chosen: null, hidesSome: true).To?.RootFolder);
    }

    [Fact]
    public void WithSeerrsDefaultVisible_ItsLeftToSeerr()
    {
        var choice = RequestDestinations.Choose([Shows("/data/tv", isDefault: true), Shows("/data/claire-shows", isDefault: false)], MediaKind.Series, chosen: null, hidesSome: true);

        Assert.Equal(new RequestDestinations.Choice(null), choice);
    }

    [Fact]
    public void AProfileThatHidesNothing_FollowsSeerrsDefault_EvenWhenItIsntALibrary()
    {
        // Seerr adds to a folder that isn't one of Flexarr's libraries, so nothing here is its default.
        var choice = RequestDestinations.Choose([Shows("/data/tv", isDefault: false), Shows("/data/claire-shows", isDefault: false)], MediaKind.Series, chosen: null, hidesSome: false);

        Assert.Equal(new RequestDestinations.Choice(null), choice);
    }

    [Fact]
    public void AChoiceThatsSinceBeenHidden_FallsBackToALibraryTheProfileSees_NotSeerrsDefault()
    {
        var first = Shows("/data/claire-shows", isDefault: false);
        var second = Shows("/data/kids-shows", isDefault: false);

        // The chosen library isn't among those the profile sees any more.
        Assert.Equal("/data/claire-shows", RequestDestinations.Choose([first, second], MediaKind.Series, chosen: Guid.NewGuid(), hidesSome: true).To?.RootFolder);
    }

    [Fact]
    public void AVisibleChoice_IsKept_AndOnlyLibrariesOfTheKindCount()
    {
        var films = new RequestDestination(Guid.NewGuid(), "Movies", MediaKind.Movie, new SeerrDestination(1, "/data/movies"), false);
        var second = Shows("/data/kids-shows", isDefault: false);

        Assert.Equal("/data/kids-shows", RequestDestinations.Choose([films, Shows("/data/claire-shows", false), second], MediaKind.Series, second.LibraryId, hidesSome: false).To?.RootFolder);
        Assert.Equal(new RequestDestinations.Choice(null, Nowhere: true), RequestDestinations.Choose([films], MediaKind.Series, chosen: null, hidesSome: true));
    }

    [Fact]
    public async Task ARequest_GoesToTheProfilesOwnLibrary_WhenSeerrsDefaultIsHiddenFromIt()
    {
        var (profile, shared, own) = await HouseholdAsync();

        var to = await ForRequestAsync(profile, Seerr.Answering(shared, own));

        Assert.Equal(new SeerrDestination(0, own), to);
    }

    [Fact]
    public async Task WhenSeerrCantSayWhereItAdds_AProfileHidingALibraryIsntSentToItsDefault()
    {
        var (profile, _, _) = await HouseholdAsync();

        await Assert.ThrowsAsync<NotRequestableException>(() => ForRequestAsync(profile, Seerr.Failing()));
    }

    [Fact]
    public async Task WhenNoLibraryTheProfileSeesIsARootFolder_ItsRequestIsntPlaced()
    {
        var (profile, shared, _) = await HouseholdAsync();

        // Sonarr's only root folder is the hidden library's.
        await Assert.ThrowsAsync<NotRequestableException>(() => ForRequestAsync(profile, Seerr.Answering(shared)));
    }

    [Fact]
    public async Task AProfileHidingNothing_AsksSeerrNothing_AndGetsItsDefault()
    {
        Assert.Null(await ForRequestAsync("owner", Seerr.Failing()));
    }

    private static readonly SeerrInstance FakeSeerr = new(new Uri("http://seerr.test"), "key");

    private async Task<SeerrDestination?> ForRequestAsync(string profileId, HttpMessageHandler seerr)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FlexarrDbContext>();
        return await RequestDestinations.ForRequestAsync(new SeerrClient(new HttpClient(seerr)), FakeSeerr, [], db, profileId, MediaKind.Series, CancellationToken.None);
    }

    /// <summary>A shared TV library (Seerr's default root folder) hidden from a new profile, and the profile's own one.</summary>
    private async Task<(string Profile, string SharedFolder, string OwnFolder)> HouseholdAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FlexarrDbContext>();
        var id = Guid.NewGuid().ToString("N");
        var shared = Library($"TV {id}", LibraryType.TvShows, $"/data/tv-{id}");
        var own = Library($"Claire’s Shows {id}", LibraryType.TvShows, $"/data/claire-{id}");
        var profile = new Profile { Id = Profile.NewId(), Name = $"Claire {id}", HiddenLibraryIds = [shared.Id] };
        db.AddRange(shared, own, profile);
        await db.SaveChangesAsync();
        return (profile.Id, $"/data/tv-{id}", $"/data/claire-{id}");
    }

    /// <summary>Seerr with one Sonarr, adding to <c>root</c> by default, with these other root folders.</summary>
    private sealed class Seerr(Func<string, HttpResponseMessage> answer) : HttpMessageHandler
    {
        public static Seerr Answering(string root, params string[] others)
        {
            return new Seerr(path => path.EndsWith("/service/sonarr", StringComparison.Ordinal)
                ? Json(new[] { new { id = 0, name = "Sonarr", is4k = false, isDefault = true, activeDirectory = root } })
                : path.EndsWith("/service/sonarr/0", StringComparison.Ordinal)
                    ? Json(new { rootFolders = others.Prepend(root).Select(p => new { path = p }) })
                    : new HttpResponseMessage(HttpStatusCode.NotFound));
        }

        public static Seerr Failing() => new(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        private static HttpResponseMessage Json(object body) => new(HttpStatusCode.OK) { Content = JsonContent.Create(body) };

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(answer(request.RequestUri!.AbsolutePath));
    }

    [Fact]
    public async Task AProfilesRequestLibraries_AreSavedAndShown_AndMustBeTheRightKind()
    {
        var shows = await AddLibraryAsync("Requests TV", LibraryType.TvShows);
        var films = await AddLibraryAsync("Requests Films", LibraryType.Movies);

        var wrong = await Client().PutAsJsonAsync(Api("/profiles/owner/request-libraries"), new { showsLibraryId = films, filmsLibraryId = shows });
        var saved = await Client().PutAsJsonAsync(Api("/profiles/owner/request-libraries"), new { showsLibraryId = shows, filmsLibraryId = (Guid?)null });
        var owner = (await Client().GetFromJsonAsync<JsonElement>(Api("/profiles"))).EnumerateArray().First(p => p.GetProperty("id").GetString() == "owner");
        await Client().PutAsJsonAsync(Api("/profiles/owner/request-libraries"), new { showsLibraryId = (Guid?)null, filmsLibraryId = (Guid?)null });

        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(shows, owner.GetProperty("requestShowsLibraryId").GetGuid());
        Assert.Equal(JsonValueKind.Null, owner.GetProperty("requestFilmsLibraryId").ValueKind);
    }

    [Fact]
    public async Task ALibraryHiddenFromAProfile_IsntWhereItsRequestsGo()
    {
        var shows = await AddLibraryAsync("Grown-ups' TV", LibraryType.TvShows);
        var films = await AddLibraryAsync("Grown-ups' Films", LibraryType.Movies);
        var music = await AddLibraryAsync("Grown-ups' Music", LibraryType.Music);
        var teen = (await (await Client().PostAsJsonAsync(Api("/profiles"), new { name = $"Teen {Guid.NewGuid():N}", hiddenLibraryIds = new[] { shows, films, music } }))
            .Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString();

        var tv = await Client().PutAsJsonAsync(Api($"/profiles/{teen}/request-libraries"), new { showsLibraryId = shows, filmsLibraryId = (Guid?)null });
        var film = await Client().PutAsJsonAsync(Api($"/profiles/{teen}/request-libraries"), new { showsLibraryId = (Guid?)null, filmsLibraryId = films });
        var album = await Client().PutAsJsonAsync(Api($"/profiles/{teen}/request-music-library"), new { libraryId = music });

        Assert.Equal(HttpStatusCode.BadRequest, tv.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, film.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, album.StatusCode);
    }

    [Fact]
    public async Task WithoutSeerr_ThereAreNoDestinations()
    {
        var destinations = await Client().GetFromJsonAsync<JsonElement>(Api("/requests/destinations"));

        Assert.Equal(0, destinations.GetArrayLength());
    }

    private HttpClient Client()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", FlexarrApiFactory.ApiKey);
        return client;
    }

    private static Uri Api(string path) => new($"/api/v1{path}", UriKind.Relative);

    private async Task<Guid> AddLibraryAsync(string name, LibraryType type)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FlexarrDbContext>();
        var library = new Library { Name = $"{name} {Guid.NewGuid():N}", Type = type };
        db.Add(library);
        await db.SaveChangesAsync();
        return library.Id;
    }
}
