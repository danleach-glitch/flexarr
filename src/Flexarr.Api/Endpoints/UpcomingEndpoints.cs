using System.Globalization;
using Flexarr.Api.Configuration;
using Flexarr.Api.Profiles;
using Flexarr.Api.Security;
using Flexarr.Core.Data;
using Flexarr.Core.Libraries;
using Flexarr.Core.Media;
using Flexarr.Core.Paths;
using Flexarr.Integrations.Arr;
using Flexarr.Integrations.Arr.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Flexarr.Core.Localization;

namespace Flexarr.Api.Endpoints;

public sealed record DownloadStateDto(double Progress, string? TimeLeft, string? Status);

/// <summary>Something Sonarr or Radarr expects soon: an episode airing or a film being released.</summary>
/// <param name="EpisodeCount">On Home and a library's Coming soon row, a show's episodes on the same day (a season
/// dropping at once) travel as one, the first of them: how many there are. Absent for a single episode.</param>
/// <param name="LastSeasonNumber">The last of those episodes' season.</param>
/// <param name="LastEpisodeNumber">The last of those episodes' number.</param>
public sealed record UpcomingDto(
    string Id,
    MediaKind Kind,
    string Title,
    string? SeriesTitle,
    int? SeasonNumber,
    int? EpisodeNumber,
    DateTime Date,
    string When,
    string? Overview,
    string? Poster,
    string? Still,
    Guid? LibraryItemId,
    bool Available,
    DownloadStateDto? Download,
    string? Source = null,
    string? ManageUrl = null,
    int? TmdbId = null,
    int? EpisodeCount = null,
    int? LastSeasonNumber = null,
    int? LastEpisodeNumber = null)
{
    /// <summary>
    /// The show's own wide artwork, for a card standing for several of its episodes (episode 1's still would speak
    /// for one of them). Never sent: it becomes <see cref="Still"/> on such a card.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ShowArt { get; init; }
}

/// <param name="Source">The Sonarr or Radarr instance it's in, by name.</param>
/// <param name="ManageUrl">That instance's queue, where a stuck download is sorted out.</param>
public sealed record DownloadDto(string Id, MediaKind Kind, string Title, string? SeriesTitle, int? SeasonNumber, int? EpisodeNumber, string? Poster, Guid? LibraryItemId, DownloadStateDto State,
    string? Source = null, string? ManageUrl = null);

public static class UpcomingEndpoints
{
    /// <summary>How long one *arr call may take before the page goes on without that instance.</summary>
    private static readonly TimeSpan CallTimeout = TimeSpan.FromSeconds(8);

    // Calendars barely change; queues move, but a minute-old progress bar is fine and spares the *arrs on every Home load.
    private static readonly TimeSpan CalendarTtl = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan QueueTtl = TimeSpan.FromMinutes(1);
    /// <summary>How long an *arr that failed once is left before it's asked again (doubling while it keeps failing).</summary>
    private static readonly TimeSpan FailureTtl = TimeSpan.FromSeconds(15);

    public static RouteGroupBuilder MapUpcomingEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/upcoming", async (int? days, IOptionsMonitor<FlexarrOptions> options, ArrClient arr, IMemoryCache cache, FlexarrDbContext db, HttpRequest request,
            ITailnet tailnet, CurrentProfile profile, CancellationToken ct) =>
            (await UpcomingAsync(Math.Clamp(days ?? 21, 1, 90), options.CurrentValue, arr, cache, db, await AppLinks.ForAsync(request, tailnet, ct), ct))
            .For(profile)).WithTags("Upcoming");

        api.MapGet("/downloads", async (IOptionsMonitor<FlexarrOptions> options, ArrClient arr, IMemoryCache cache, FlexarrDbContext db, HttpRequest request,
            ITailnet tailnet, CurrentProfile profile, CancellationToken ct) =>
        {
            var downloads = await DownloadsAsync(options.CurrentValue, arr, cache, db, await AppLinks.ForAsync(request, tailnet, ct), ct);
            return profile.IsMainProfile ? downloads : [.. downloads.Select(d => d with { ManageUrl = null })];
        }).WithTags("Upcoming");

        return api;
    }

    /// <summary>
    /// What's coming, as <paramref name="profile"/> is told it: the link into Sonarr or Radarr says where they are, so
    /// only the main profile, who manages them, is given it.
    /// </summary>
    public static List<UpcomingDto> For(this List<UpcomingDto> upcoming, CurrentProfile profile)
    {
        ArgumentNullException.ThrowIfNull(upcoming);
        ArgumentNullException.ThrowIfNull(profile);
        return profile.IsMainProfile ? upcoming : [.. upcoming.Select(u => u with { ManageUrl = null })];
    }

    /// <summary>How far after a show's first episode in a group another still joins it: the same evening or day.</summary>
    private static readonly TimeSpan SameDay = TimeSpan.FromHours(12);

    /// <summary>
    /// A row's worth of what's coming: not yet in, from 12 hours ago on, and a show's episodes within 12 hours of
    /// each other's first as one entry, so a season dropping at once takes one place rather than the whole row. By
    /// time apart, not by calendar day, so no time zone decides it: two episodes either side of midnight stay
    /// together wherever the server and the viewer are, and a show out every day still gets a card a day.
    /// </summary>
    public static List<UpcomingDto> ForRow(this IEnumerable<UpcomingDto> upcoming, DateTime now, int count = 16)
    {
        ArgumentNullException.ThrowIfNull(upcoming);
        var groups = new List<List<UpcomingDto>>();
        var open = new Dictionary<(string Title, string? Show), List<UpcomingDto>>();
        foreach (var u in upcoming.Where(u => !u.Available && u.Date >= now.AddHours(-12)).OrderBy(u => u.Date))
        {
            if (u.Kind != MediaKind.Episode || u.SeriesTitle is null)
            {
                groups.Add([u]);
                continue;
            }

            // The show by its title and which show it is (in the library, else its poster), so two shows called
            // "Ghosts" stay apart.
            var show = (u.SeriesTitle, u.LibraryItemId?.ToString() ?? u.Poster);
            if (open.TryGetValue(show, out var group) && u.Date - group[0].Date <= SameDay)
            {
                group.Add(u);
            }
            else
            {
                open[show] = group = [u];
                groups.Add(group);
            }
        }

        return [.. groups.Take(count).Select(Together)];
    }

    /// <summary>A show's episodes out together as the first of them, saying how many and up to which.</summary>
    private static UpcomingDto Together(List<UpcomingDto> episodes)
    {
        if (episodes.Count < 2)
        {
            return episodes[0];
        }

        var ordered = episodes.OrderBy(e => e.SeasonNumber).ThenBy(e => e.EpisodeNumber).ToList();
        var (first, last) = (ordered[0], ordered[^1]);
        return first with
        {
            Date = episodes.Min(e => e.Date),
            Download = Downloading(episodes),
            Still = first.ShowArt ?? first.Still,
            EpisodeCount = episodes.Count,
            LastSeasonNumber = last.SeasonNumber,
            LastEpisodeNumber = last.EpisodeNumber,
        };
    }

    /// <summary>
    /// The group's download as a whole: how far all its episodes have got together (one not started counts as
    /// none), so one episode's 90% doesn't stand for the season. None while none of them is downloading.
    /// </summary>
    private static DownloadStateDto? Downloading(List<UpcomingDto> episodes) =>
        episodes.Any(e => e.Download is not null)
            ? new DownloadStateDto(Math.Round(episodes.Average(e => e.Download?.Progress ?? 0), 3), null, null)
            : null;

    /// <param name="links">Where the browser asking opens Sonarr and Radarr.</param>
    public static async Task<List<UpcomingDto>> UpcomingAsync(int days, FlexarrOptions options, ArrClient arr, IMemoryCache? cache, FlexarrDbContext db, AppLinks links, CancellationToken ct) =>
        [.. (await UpcomingWithFoldersAsync(days, options, arr, cache, db, links, ct)).Select(u => u.Upcoming)];

    /// <summary>
    /// What's coming to one film or TV library: a title already in Flexarr counts where it is; one not yet in any
    /// library counts by the folder Sonarr or Radarr keeps it in (through the path mappings), else in the oldest
    /// library of its kind, so it shows somewhere rather than nowhere.
    /// </summary>
    public static async Task<List<UpcomingDto>> ForLibraryAsync(Library library, int days, FlexarrOptions options, ArrClient arr, IMemoryCache? cache, FlexarrDbContext db,
        CancellationToken ct)
    {
        MediaKind? kind = library.Type switch
        {
            LibraryType.Movies => MediaKind.Movie,
            LibraryType.TvShows => MediaKind.Episode,
            _ => null,
        };
        if (kind is null || options.Arr.All(a => a.Kind != (kind == MediaKind.Movie ? ArrKind.Radarr : ArrKind.Sonarr)))
        {
            return [];
        }

        var upcoming = (await UpcomingWithFoldersAsync(days, options, arr, cache, db, AppLinks.None, ct)).Where(u => u.Upcoming.Kind == kind).ToList();
        var inLibrary = upcoming.Select(u => u.Upcoming.LibraryItemId).OfType<Guid>().Distinct().ToList();
        var libraryOf = await db.MediaItems.Where(i => inLibrary.Contains(i.Id)).Select(i => new { i.Id, i.LibraryId }).ToDictionaryAsync(i => i.Id, i => i.LibraryId, ct);
        var sameKind = await db.Libraries.AsNoTracking().Where(l => l.Type == library.Type).OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)
            .Select(l => new { l.Id, Folders = l.Folders.Select(f => f.Path).ToList() }).ToListAsync(ct);
        var oldest = sameKind.FirstOrDefault()?.Id;

        bool Here((UpcomingDto Upcoming, string? Folder) u)
        {
            if (u.Upcoming.LibraryItemId is { } item)
            {
                return libraryOf.TryGetValue(item, out var where) && where == library.Id;
            }

            var path = string.IsNullOrEmpty(u.Folder) ? null : PathMapper.Map(u.Folder, options.PathMappings);
            var homes = path is null ? [] : sameKind.Where(l => l.Folders.Any(f => PathComparison.IsUnder(path, f, PathComparison.FileSystemComparison))).Select(l => l.Id).ToList();
            return homes.Count > 0 ? homes.Contains(library.Id) : oldest == library.Id;
        }

        return [.. upcoming.Where(Here).Select(u => u.Upcoming)];
    }

    /// <summary>The calendar, each with the folder its *arr keeps it in (for placing it in a library; never sent).</summary>
    private static async Task<List<(UpcomingDto Upcoming, string? Folder)>> UpcomingWithFoldersAsync(int days, FlexarrOptions options, ArrClient arr, IMemoryCache? cache,
        FlexarrDbContext db, AppLinks links, CancellationToken ct)
    {
        // From yesterday (a day's slack either side of UTC for the viewer's own "yesterday").
        var today = DateTime.UtcNow.Date;
        var start = today.AddDays(-2);
        var end = today.AddDays(days);
        var range = $"calendar:{start:yyyy-MM-dd}:{end:yyyy-MM-dd}";
        var sonarrs = options.Arr.Where(a => a.Kind == ArrKind.Sonarr).ToList();
        var radarrs = options.Arr.Where(a => a.Kind == ArrKind.Radarr).ToList();

        // Every instance at once, so a slow one costs its own wait rather than adding to everyone else's.
        var queueTask = QueueAsync(options, arr, cache, ct);
        var episodeTasks = sonarrs.Select(sonarr => CachedAsync(cache, Key(sonarr, range), CalendarTtl,
            token => arr.GetCalendarAsync<SonarrEpisode>(sonarr, start, end, token), ct)).ToList();
        var movieTasks = radarrs.Select(radarr => CachedAsync(cache, Key(radarr, range), CalendarTtl,
            token => arr.GetCalendarAsync<RadarrMovie>(radarr, start, end, token), ct)).ToList();
        var queue = await queueTask;
        var episodeCalendars = await Task.WhenAll(episodeTasks);
        var movieCalendars = await Task.WhenAll(movieTasks);

        // Look up just the titles on the calendar, not every id in the library.
        var series = await SeriesIndexAsync(db, episodeCalendars.SelectMany(c => c).Select(e => e.Series?.TvdbId), ct);
        var tmdbIds = movieCalendars.SelectMany(c => c).Select(m => m.TmdbId.ToString(CultureInfo.InvariantCulture)).Distinct().ToList();
        // Not ToDictionary: a film can be in the library twice (two folders), sharing one TMDB id.
        var movies = new Dictionary<string, Guid?>(StringComparer.Ordinal);
        foreach (var m in await db.MediaItems.Where(i => i.Kind == MediaKind.Movie && i.TmdbId != null && tmdbIds.Contains(i.TmdbId)).Select(i => new { i.Id, i.TmdbId }).ToListAsync(ct))
        {
            movies.TryAdd(m.TmdbId!, m.Id);
        }

        var elsewhere = await HiddenTitles.ForAsync(db, options.PathMappings,
            episodeCalendars.SelectMany(c => c).Select(e => e.Series?.TvdbId), tmdbIds, ct);
        var results = new List<(UpcomingDto Upcoming, string? Folder)>();

        foreach (var (sonarr, calendar) in sonarrs.Zip(episodeCalendars))
        {
            foreach (var episode in calendar)
            {
                var show = episode.Series;
                if (elsewhere.HidesSeries(show?.TvdbId, show?.Path, series))
                {
                    continue;
                }

                var itemId = show is null ? null : series.GetValueOrDefault(show.TvdbId.ToString(CultureInfo.InvariantCulture));
                var date = episode.AirDateUtc ?? DateTime.Parse(episode.AirDate ?? DateTime.UtcNow.ToString("O"), CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
                queue.TryGetValue($"sonarr-{episode.Id}", out var download);
                results.Add((new UpcomingDto(
                    $"sonarr-{sonarr.Name}-{episode.Id}", MediaKind.Episode, episode.Title ?? Loc.T("TBA"), show?.Title,
                    episode.SeasonNumber, episode.EpisodeNumber, date, Loc.T("Airs"), episode.Overview,
                    Remote(show?.Images.FirstOrDefault(i => i.CoverType == "poster")?.RemoteUrl),
                    Remote(episode.Images.FirstOrDefault(i => i.CoverType == "screenshot")?.RemoteUrl ?? show?.Images.FirstOrDefault(i => i.CoverType == "fanart")?.RemoteUrl),
                    itemId, episode.HasFile, download, sonarr.Name,
                    show?.TitleSlug is { } slug ? links.Open(sonarr.BaseUrl, sonarr.WebUrl, $"series/{slug}") : null)
                {
                    ShowArt = Remote(show?.Images.FirstOrDefault(i => i.CoverType == "fanart")?.RemoteUrl),
                }, show?.Path));
            }
        }

        foreach (var (radarr, calendar) in radarrs.Zip(movieCalendars))
        {
            foreach (var movie in calendar.Where(m => !elsewhere.HidesMovie(m.TmdbId, m.Path, movies)))
            {
                // A film appears once, on its next release in the window: cinema, then digital, then disc.
                var (date, when) = new[] { (movie.InCinemas, Loc.T("In cinemas")), (movie.DigitalRelease, Loc.T("Digital release")), (movie.PhysicalRelease, Loc.T("On disc")) }
                    .Where(r => r.Item1 is { } d && d >= start && d <= end)
                    .Select(r => (r.Item1!.Value, r.Item2))
                    .DefaultIfEmpty((movie.ReleaseDate ?? end, Loc.T("Released")))
                    .First();
                queue.TryGetValue($"radarr-{movie.Id}", out var download);
                results.Add((new UpcomingDto(
                    $"radarr-{radarr.Name}-{movie.Id}", MediaKind.Movie, movie.Title, null, null, null, date, when, movie.Overview,
                    Remote(movie.Images.FirstOrDefault(i => i.CoverType == "poster")?.RemoteUrl),
                    Remote(movie.Images.FirstOrDefault(i => i.CoverType == "fanart")?.RemoteUrl),
                    movies.GetValueOrDefault(movie.TmdbId.ToString(CultureInfo.InvariantCulture)), movie.HasFile, download, radarr.Name,
                    movie.TitleSlug is { } slug ? links.Open(radarr.BaseUrl, radarr.WebUrl, $"movie/{slug}") : null, movie.TmdbId), movie.Path));
            }
        }

        // Something in no library yet is shown unless the profile can't see any library of its kind.
        var hidden = await LibraryVisibility.HiddenTypesAsync(db, ct);
        // Two Sonarrs or Radarrs with the same title give one line, by the copy already in if either is.
        return results.Where(r => r.Upcoming.LibraryItemId is not null || !hidden.Hides(r.Upcoming.Kind))
            .GroupBy(r => (r.Upcoming.Kind, r.Upcoming.TmdbId, r.Upcoming.TmdbId is null ? r.Upcoming.SeriesTitle ?? r.Upcoming.Title : null, r.Upcoming.SeasonNumber, r.Upcoming.EpisodeNumber))
            .Select(g => g.OrderByDescending(r => r.Upcoming.Available).First())
            .OrderBy(r => r.Upcoming.Date).ToList();
    }

    public static async Task<List<DownloadDto>> DownloadsAsync(FlexarrOptions options, ArrClient arr, IMemoryCache? cache, FlexarrDbContext db, AppLinks links, CancellationToken ct)
    {
        var instances = options.Arr.Where(a => a.Kind is ArrKind.Sonarr or ArrKind.Radarr).ToList();
        var queues = await Task.WhenAll(instances.Select(instance => QueueOfAsync(instance, arr, cache, ct)));
        var series = await SeriesIndexAsync(db, queues.SelectMany(q => q).Select(q => q.Series?.TvdbId), ct);
        var queued = queues.SelectMany(q => q).ToList();
        var elsewhere = await HiddenTitles.ForAsync(db, options.PathMappings, queued.Select(q => q.Series?.TvdbId),
            queued.Select(q => q.Movie?.TmdbId.ToString(CultureInfo.InvariantCulture)).OfType<string>(), ct);
        var downloads = new List<DownloadDto>();
        foreach (var (instance, queue) in instances.Zip(queues))
        {
            foreach (var q in queue)
            {
                var hiddenHere = instance.Kind == ArrKind.Sonarr
                    ? elsewhere.HidesSeries(q.Series?.TvdbId, q.Series?.Path, series)
                    : q.Movie is { } m && elsewhere.HidesMovie(m.TmdbId, m.Path, null);
                if (hiddenHere)
                {
                    continue;
                }

                var state = new DownloadStateDto(Math.Round(q.Progress, 3), q.Timeleft, q.TrackedDownloadState ?? q.Status);
                var queuePage = links.Open(instance.BaseUrl, instance.WebUrl, "activity/queue");
                downloads.Add(instance.Kind == ArrKind.Sonarr
                    ? new DownloadDto($"q-{instance.Name}-{q.Id}", MediaKind.Episode, q.Episode?.Title ?? q.Title ?? "Episode", q.Series?.Title,
                        q.Episode?.SeasonNumber, q.Episode?.EpisodeNumber, Remote(q.Series?.Images.FirstOrDefault(i => i.CoverType == "poster")?.RemoteUrl),
                        q.Series is null ? null : series.GetValueOrDefault(q.Series.TvdbId.ToString(CultureInfo.InvariantCulture)), state, instance.Name, queuePage)
                    : new DownloadDto($"q-{instance.Name}-{q.Id}", MediaKind.Movie, q.Movie?.Title ?? q.Title ?? "Movie", null, null, null,
                        Remote(q.Movie?.Images.FirstOrDefault(i => i.CoverType == "poster")?.RemoteUrl), null, state, instance.Name, queuePage));
            }
        }

        var hidden = await LibraryVisibility.HiddenTypesAsync(db, ct);
        return downloads.Where(d => d.LibraryItemId is not null || !hidden.Hides(d.Kind)).OrderByDescending(d => d.State.Progress).ToList();
    }

    /// <summary>Queue entries keyed by "sonarr-{episodeId}" / "radarr-{movieId}".</summary>
    internal static Task<Dictionary<string, DownloadStateDto>> QueueAsync(FlexarrOptions options, ArrClient arr, CancellationToken ct) =>
        QueueAsync(options, arr, null, ct);

    /// <inheritdoc cref="QueueAsync(FlexarrOptions, ArrClient, CancellationToken)"/>
    internal static async Task<Dictionary<string, DownloadStateDto>> QueueAsync(FlexarrOptions options, ArrClient arr, IMemoryCache? cache, CancellationToken ct)
    {
        var instances = options.Arr.Where(a => a.Kind is ArrKind.Sonarr or ArrKind.Radarr).ToList();
        var queues = await Task.WhenAll(instances.Select(instance => QueueOfAsync(instance, arr, cache, ct)));
        var map = new Dictionary<string, DownloadStateDto>(StringComparer.Ordinal);
        foreach (var (instance, queue) in instances.Zip(queues))
        {
            foreach (var q in queue)
            {
                var key = instance.Kind == ArrKind.Sonarr ? $"sonarr-{q.EpisodeId}" : $"radarr-{q.MovieId}";
                map.TryAdd(key, new DownloadStateDto(Math.Round(q.Progress, 3), q.Timeleft, q.TrackedDownloadState ?? q.Status));
            }
        }

        return map;
    }

    private static Task<IReadOnlyList<ArrQueueItem>> QueueOfAsync(ArrInstance instance, ArrClient arr, IMemoryCache? cache, CancellationToken ct) =>
        CachedAsync(cache, Key(instance, "queue"), QueueTtl, token => arr.GetQueueAsync(instance, token), ct);

    /// <summary>Library shows by TVDB id, for just the ids asked about.</summary>
    private static async Task<Dictionary<string, Guid?>> SeriesIndexAsync(FlexarrDbContext db, IEnumerable<int?> tvdbIds, CancellationToken ct)
    {
        var wanted = tvdbIds.OfType<int>().Distinct().Select(id => id.ToString(CultureInfo.InvariantCulture)).ToList();
        var map = new Dictionary<string, Guid?>(StringComparer.Ordinal);
        if (wanted.Count == 0)
        {
            return map;
        }

        foreach (var s in await db.MediaItems.Where(i => i.Kind == MediaKind.Series && i.TvdbId != null && wanted.Contains(i.TvdbId)).Select(i => new { i.Id, i.TvdbId }).ToListAsync(ct))
        {
            map.TryAdd(s.TvdbId!, s.Id);
        }

        return map;
    }

    /// <summary>
    /// Titles in a library hidden from this profile (someone else's shows), which Coming soon and Downloads leave out
    /// rather than show as new: known by their id there, or by the *arr keeping them in one of its folders.
    /// </summary>
    private sealed class HiddenTitles
    {
        private static readonly HiddenTitles None = new([], [], [], [], []);
        private readonly HashSet<string> _series;
        private readonly HashSet<string> _movies;
        private readonly List<string> _hiddenFolders;
        private readonly List<string> _visibleFolders;
        private readonly IReadOnlyList<PathMapping> _mappings;

        private HiddenTitles(HashSet<string> series, HashSet<string> movies, List<string> hiddenFolders, List<string> visibleFolders, IReadOnlyList<PathMapping> mappings)
        {
            (_series, _movies, _hiddenFolders, _visibleFolders, _mappings) = (series, movies, hiddenFolders, visibleFolders, mappings);
        }

        public static async Task<HiddenTitles> ForAsync(FlexarrDbContext db, IReadOnlyList<PathMapping> mappings, IEnumerable<int?> tvdbIds, IEnumerable<string> tmdbIds,
            CancellationToken ct)
        {
            var hidden = db.HiddenLibraryIds.ToList();
            if (hidden.Count == 0)
            {
                return None;
            }

            var tvdb = tvdbIds.OfType<int>().Distinct().Select(id => id.ToString(CultureInfo.InvariantCulture)).ToList();
            var tmdb = tmdbIds.Distinct().ToList();
            var items = db.MediaItems.IgnoreQueryFilters().Where(i => hidden.Contains(i.LibraryId));
            var series = tvdb.Count == 0 ? [] : await items.Where(i => i.Kind == MediaKind.Series && i.TvdbId != null && tvdb.Contains(i.TvdbId)).Select(i => i.TvdbId!).ToListAsync(ct);
            var movies = tmdb.Count == 0 ? [] : await items.Where(i => i.Kind == MediaKind.Movie && i.TmdbId != null && tmdb.Contains(i.TmdbId)).Select(i => i.TmdbId!).ToListAsync(ct);
            var folders = await db.LibraryFolders.Select(f => new { f.LibraryId, f.Path }).ToListAsync(ct);
            return new HiddenTitles([.. series], [.. movies],
                [.. folders.Where(f => hidden.Contains(f.LibraryId)).Select(f => f.Path)],
                [.. folders.Where(f => !hidden.Contains(f.LibraryId)).Select(f => f.Path)], mappings);
        }

        /// <param name="visible">The profile's own shows by TVDB id: one it can see somewhere is never hidden.</param>
        public bool HidesSeries(int? tvdbId, string? path, Dictionary<string, Guid?> visible)
        {
            var id = tvdbId?.ToString(CultureInfo.InvariantCulture);
            return !(id is not null && visible.ContainsKey(id)) && ((id is not null && _series.Contains(id)) || InHiddenFolder(path));
        }

        public bool HidesMovie(int tmdbId, string? path, Dictionary<string, Guid?>? visible)
        {
            var id = tmdbId.ToString(CultureInfo.InvariantCulture);
            return !(visible?.ContainsKey(id) ?? false) && (_movies.Contains(id) || InHiddenFolder(path));
        }

        /// <summary>Where the *arr keeps it is in a hidden library's folder, and not also in one the profile can see.</summary>
        private bool InHiddenFolder(string? arrPath)
        {
            if (string.IsNullOrEmpty(arrPath) || _hiddenFolders.Count == 0)
            {
                return false;
            }

            var path = PathMapper.Map(arrPath, _mappings);
            return _hiddenFolders.Any(f => PathComparison.IsUnder(path, f, PathComparison.FileSystemComparison))
                && !_visibleFolders.Any(f => PathComparison.IsUnder(path, f, PathComparison.FileSystemComparison));
        }
    }

    private static string Key(ArrInstance instance, string what) => $"arr:{instance.Kind}:{instance.Name}:{instance.BaseUrl}:{what}";

    /// <summary>Moved on to drop every cached *arr answer at once.</summary>
    private static long _generation;

    /// <summary>
    /// Forgets the cached calendars and queues, so the next page load asks Sonarr and Radarr again: a webhook means
    /// something just downloaded or was added, and it shouldn't show as still on its way for another minute or two.
    /// </summary>
    public static void ForgetArrCalls() => Interlocked.Increment(ref _generation);

    /// <summary>How long an answer may be shown while a fresh one is fetched, once its own time is up.</summary>
    private static readonly TimeSpan StaleFor = TimeSpan.FromMinutes(30);

    /// <summary>The longest an *arr that keeps failing is left before it's asked again.</summary>
    private static readonly TimeSpan MaxBackoff = TimeSpan.FromMinutes(5);

    /// <summary>One *arr call's last good answer, the call under way if any, and how it's been failing.</summary>
    private sealed class ArrCall<T>
    {
        public readonly Lock Gate = new();
        public long Generation = -1;
        public int Run;
        public IReadOnlyList<T>? Value;
        public DateTime FetchedAt;
        public Task<IReadOnlyList<T>?>? Running;
        public int Failures;
        public DateTime RetryAt;
    }

    /// <summary>How long to leave an *arr that has failed <paramref name="failures"/> times in a row: 15 seconds, doubling, at most 5 minutes.</summary>
    internal static TimeSpan Backoff(int failures) =>
        TimeSpan.FromTicks(Math.Min(MaxBackoff.Ticks, FailureTtl.Ticks * (1L << Math.Clamp(failures - 1, 0, 10))));

    /// <summary>
    /// One *arr call, shared by everyone loading the page. One call per key is under way at a time. Once its answer is
    /// older than <paramref name="ttl"/>, it's still shown while a fresh one is fetched in the background, so a slow
    /// Sonarr doesn't hold up Home. Only the very first ask waits for the answer; an *arr that's down or too slow
    /// contributes nothing and is asked again in the background, less often the longer it stays down.
    /// </summary>
    internal static async Task<IReadOnlyList<T>> CachedAsync<T>(IMemoryCache? cache, string key, TimeSpan ttl, Func<CancellationToken, Task<IReadOnlyList<T>>> call, CancellationToken ct,
        TimeProvider? clock = null)
    {
        clock ??= TimeProvider.System;
        if (cache is null)
        {
            return await CallAsync(call, ct) ?? [];
        }

        var slot = cache.GetOrCreate(key, e =>
        {
            e.SlidingExpiration = StaleFor; // dates move on, and an instance removed is never asked again
            return new ArrCall<T>();
        })!;
        Task<IReadOnlyList<T>?> waitFor;
        lock (slot.Gate)
        {
            var now = clock.GetUtcNow().UtcDateTime;
            var generation = Interlocked.Read(ref _generation);
            if (slot.Generation != generation)
            {
                // Forgotten since (a webhook): nothing kept is used, and an *arr that just sent one is up.
                (slot.Generation, slot.Value, slot.Running, slot.Failures, slot.RetryAt) = (generation, null, null, 0, DateTime.MinValue);
                slot.Run++;
            }

            var kept = slot.Value is not null && now - slot.FetchedAt < StaleFor ? slot.Value : null;
            if (kept is not null && now - slot.FetchedAt < ttl)
            {
                return kept;
            }

            if (slot.Running is null && now >= slot.RetryAt)
            {
                var run = ++slot.Run;
                slot.Running = Task.Run(() => RefreshAsync(slot, run, generation, call, clock), CancellationToken.None);
            }

            // Out of date, or the *arr is failing: what there is now, while it's asked again in the background.
            if (kept is not null || slot.Failures > 0 || slot.Running is null)
            {
                return kept ?? [];
            }

            waitFor = slot.Running;
        }

        return await waitFor.WaitAsync(ct) ?? [];
    }

    private static async Task<IReadOnlyList<T>?> RefreshAsync<T>(ArrCall<T> slot, int run, long generation, Func<CancellationToken, Task<IReadOnlyList<T>>> call,
        TimeProvider clock)
    {
        var result = await CallAsync(call, CancellationToken.None);
        lock (slot.Gate)
        {
            if (slot.Run == run)
            {
                slot.Running = null;
                // An answer that was under way when a webhook said things changed may predate the change: it's given to
                // whoever was waiting for it, but not kept.
                if (Interlocked.Read(ref _generation) == generation)
                {
                    if (result is not null)
                    {
                        (slot.Value, slot.FetchedAt, slot.Failures, slot.RetryAt) = (result, clock.GetUtcNow().UtcDateTime, 0, DateTime.MinValue);
                    }
                    else
                    {
                        slot.Failures++;
                        slot.RetryAt = clock.GetUtcNow().UtcDateTime + Backoff(slot.Failures);
                    }
                }
            }
        }

        return result;
    }

    /// <summary>The call, given <see cref="CallTimeout"/>; null if the *arr is down, too slow or answers nonsense.</summary>
    private static async Task<IReadOnlyList<T>?> CallAsync<T>(Func<CancellationToken, Task<IReadOnlyList<T>>> call, CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(CallTimeout);
        try
        {
            return await call(timeout.Token);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // Anything at all: run in the background, a call that threw would otherwise never be retried.
            return null;
        }
    }

    private static string? Remote(string? url) => ImageEndpoints.RemoteUrl(url);
}
