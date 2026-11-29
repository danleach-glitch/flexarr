using System.Globalization;
using Flexarr.Api.Playback;
using Flexarr.Api.Profiles;
using Flexarr.Core.Data;
using Flexarr.Core.Libraries;
using Flexarr.Core.Media;
using Microsoft.EntityFrameworkCore;
using Flexarr.Core.Localization;

namespace Flexarr.Api.Endpoints;

/// <param name="Playlists">For the "playlists" style: the profile's playlists, which aren't items (Items is empty then).</param>
/// <param name="Mixes">For the "mixes" style: the profile's daily mixes, which aren't items either.</param>
/// <param name="Channels">For the "live" style: the profile's favourite channels with what's on, which aren't items either.</param>
public sealed record HomeRowDto(string Id, string Title, string Style, IReadOnlyList<ItemSummaryDto> Items, string? Link = null,
    IReadOnlyList<Playlists.PlaylistSummaryDto>? Playlists = null, IReadOnlyList<MixSummaryDto>? Mixes = null,
    IReadOnlyList<LiveTv.LiveChannelDto>? Channels = null)
{
    /// <summary>Whether there's anything to show: a row of items, of playlists, of mixes or of channels.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool HasContent => Items.Count > 0 || Playlists is { Count: > 0 } || Mixes is { Count: > 0 } || Channels is { Count: > 0 };
}

/// <param name="Resume">What the first featured title's Play button resumes (the episode, for a show), when it comes from Continue Watching.</param>
/// <param name="Resumes">What each part-played featured title's Play button resumes, by the title's id: a film part watched, or a
/// show's episode part watched or up next. Titles not started are left out.</param>
/// <param name="PlacesPodcasts">
/// Home's rows place the New podcasts row (an empty "podcasts-new" row the app fills), and leave it out when it's
/// switched off. Absent from servers before 0.58, where each app placed it after Continue watching itself.
/// </param>
public sealed record HomeDto(IReadOnlyList<ItemSummaryDto> Featured, IReadOnlyDictionary<Guid, string?> Overviews, IReadOnlyList<HomeRowDto> Rows, IReadOnlyList<UpcomingDto> Upcoming, int Downloading, ItemSummaryDto? Resume = null,
    IReadOnlyDictionary<Guid, ItemSummaryDto>? Resumes = null, bool? PlacesPodcasts = null);

public sealed record SearchPersonDto(Guid Id, string Name, string? Image, int Credits);

/// <summary>A track that matched a search, with the name of the album it's on (its summary only names the artist).</summary>
public sealed record SearchTrackDto(ItemSummaryDto Item, string? Album);

/// <summary>Titles are films, shows and artists (everything top-level); albums and tracks come grouped on their own.</summary>
public sealed record SearchResultsDto(
    IReadOnlyList<ItemSummaryDto> Titles,
    IReadOnlyList<ItemSummaryDto> Episodes,
    IReadOnlyList<SearchPersonDto> People,
    IReadOnlyList<string> Genres,
    IReadOnlyList<ItemSummaryDto> Albums,
    IReadOnlyList<SearchTrackDto> Tracks,
    // Audiobooks, and their series, apart from films and shows. Absent from servers before 0.58.
    IReadOnlyList<ItemSummaryDto>? Books = null,
    IReadOnlyList<Books.BookSeriesSearchDto>? BookSeries = null,
    // Each matching genre with a library it's in, so it opens that library's genre. Absent from servers before 0.59.
    IReadOnlyList<SearchGenreDto>? GenreLibraries = null);

/// <summary>A genre that matched a search, in one library of the kind that has it (its albums for music).</summary>
public sealed record SearchGenreDto(string Name, Guid LibraryId, string Library, LibraryType Type, int Count);

public sealed record GenreDto(string Name, int Movies, int Shows, string? Backdrop);

/// <summary>A genre in one library: how many of its titles have it, and a backdrop from one of them (absent before 0.54).</summary>
/// <param name="Covers">A music genre without a backdrop: up to three of its albums' covers, newest first, for the tile
/// instead (as a book genre's). Null otherwise. Absent from servers before 0.59.</param>
public sealed record LibraryGenreDto(string Name, int Count, string? Backdrop, IReadOnlyList<string>? Covers = null);

public static partial class DiscoveryEndpoints
{
    private const int RowSize = 20;

    public static RouteGroupBuilder MapDiscoveryEndpoints(this RouteGroupBuilder api)
    {
        // listening: what the app can open from the Continue row besides films and shows ("books,podcasts"). Older
        // apps send nothing and get the row as it always was.
        api.MapGet("/home", async (string? listening, FlexarrDbContext db, CurrentProfile profile, IServiceProvider services, HttpRequest request, CancellationToken ct) =>
        {
            // Home is kept for everyone who asks, so the links into Sonarr and Radarr are made for each browser here.
            async Task<HomeDto> Linked(HomeDto home)
            {
                if (home.Upcoming.All(u => u.ManageUrl is null))
                {
                    return home;
                }

                var links = await AppLinks.ForAsync(request, services.GetRequiredService<Security.ITailnet>(), ct);
                return home with { Upcoming = [.. home.Upcoming.Select(u => u with { ManageUrl = links.Open(u.ManageUrl) })] };
            }

            var me = profile.Id;
            var options = services.GetRequiredService<Microsoft.Extensions.Options.IOptionsMonitor<Configuration.FlexarrOptions>>().CurrentValue;
            // The profile's own rows, or the server's while it hasn't chosen.
            var cache = services.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>();
            // Kept a minute, until anything is written, this profile watches something or the settings change (see HomeCache).
            var version = DataVersion.Current;
            var profileVersion = DataVersion.ForProfile(me);
            var homeKey = HomeCache.Key(db, profile, listening, DateTime.UtcNow);
            if (HomeCache.TryGet(cache, homeKey, version, profileVersion, options, out var kept))
            {
                return await Linked(kept);
            }

            var homeLayout = await LayoutEndpoints.ForProfileAsync(db, options, me, ct);
            var arr = services.GetRequiredService<Flexarr.Integrations.Arr.ArrClient>();
            var rows = new List<HomeRowDto>();
            var states = db.PlaybackStates.Where(p => p.UserId == me);
            var topLevel = db.MediaItems.Where(i => i.ParentId == null);
            // Rows across libraries show a linked title once. A row for one library looks through topLevel.
            var titles = topLevel.OnePerTitle();
            var unwatchedMovies = titles.Where(i => i.Kind == MediaKind.Movie && !i.PlaybackStates.Any(p => p.UserId == me && p.Watched));

            // Recordings are in Live TV, not a library with a row of its own.
            var libraries = (await db.Libraries.OrderBy(l => l.Name).ToListAsync(ct))
                .Where(l => !(options.LiveTv?.Account is not null && RecordingsLibrary.Is(l))).ToList();

            // Books and podcast episodes join the row when the app can open them and the profile wants them there, and
            // the row is on in Settings › Home (switched off, books keep their own Continue listening row).
            var asked = LayoutEndpoints.IsOn(homeLayout.Home, "continue") && Listening.Parse(listening) is { Any: true } kinds
                && await db.Profiles.Where(p => p.Id == me).Select(p => p.ListeningInContinue).FirstOrDefaultAsync(ct)
                ? kinds : default;
            List<Guid> listenBooks = asked.Books ? [.. libraries.Where(l => l.Type == LibraryType.Audiobooks).Select(l => l.Id)] : [];
            List<Guid> listenPodcasts = asked.Podcasts ? [.. libraries.Where(l => l.Type == LibraryType.Podcasts).Select(l => l.Id)] : [];
            // continueWatching is films and shows only: the hero resumes what it holds, and has no way to play a book.
            var (continueWatching, continueRow) = await ContinueWatchingOrListeningAsync(db, me, RowSize, listenBooks, listenPodcasts, ct);
            if (continueRow.Count > 0)
            {
                // "or listening" only when there's something to listen to in it, not for every profile that could.
                var listeningIn = continueRow.Any(i => i.Kind is MediaKind.Audiobook or MediaKind.PodcastEpisode);
                rows.Add(new HomeRowDto("continue", listeningIn ? Loc.T("Continue watching or listening") : Loc.T(Words.ContinueWatching), "wide", continueRow));
            }

            // Titles from this profile's watchlist it can play now; nothing until something on the list is in. A kids profile has none.
            if (!db.ServesKids && LayoutEndpoints.IsOn(homeLayout.Home, Watchlist.WatchlistService.HomeRowId))
            {
                var ready = await services.GetRequiredService<Watchlist.WatchlistService>().ReadyAsync(me, RowSize, ct);
                rows.Add(new HomeRowDto(Watchlist.WatchlistService.HomeRowId, Loc.T("Ready from your watchlist"), "poster", ready, "/watchlist"));
            }

            // Children watch their favourites again and again: on a kids profile, what it finished last comes next.
            var kids = db.ServesKids;
            if (kids && await WatchAgainAsync(db, me, ct) is { Count: > 0 } again)
            {
                rows.Add(new HomeRowDto(WatchAgainRow, Loc.T("Watch again"), "poster", again));
            }

            // The channel watched last, then the profile's favourites, with what's on them; nothing until there's one.
            if (options.LiveTv?.Account is not null && !db.ServesKids && LayoutEndpoints.IsOn(homeLayout.Home, "live-tv"))
            {
                var channels = await LiveTv.LiveTvEndpoints.HomeChannelsAsync(db, me, DateTime.UtcNow, ct);
                rows.Add(new HomeRowDto("live-tv", Loc.T(Words.LiveTv), "live", [], "/livetv", Channels: channels));
            }

            // One row for each library, or (as it starts) one for all the film libraries and one for all the TV ones.
            var combine = homeLayout.CombineLibraries;
            foreach (var group in libraries.Where(l => l.Type is LibraryType.Movies or LibraryType.TvShows or LibraryType.HomeVideos).GroupBy(l => combine ? (object)l.Type : l.Id))
            {
                var first = group.First();
                var movies = first.Type == LibraryType.Movies;
                var ids = group.Select(l => l.Id).ToList();
                // "in {library}" only when there's more than one library of the kind to tell apart.
                var rowKind = movies ? "movies" : first.Type == LibraryType.HomeVideos ? "home" : "shows";
                var title = !combine && libraries.Count(l => l.Type == first.Type) > 1
                    ? Loc.T("{kind, select, movies {Latest unwatched movies in {library}} home {Latest unwatched home videos in {library}} other {Latest unwatched shows in {library}}}",
                        new { kind = rowKind, library = first.Name })
                    : Loc.T("{kind, select, movies {Latest unwatched movies} home {Latest unwatched home videos} other {Latest unwatched shows}}", new { kind = rowKind });
                // Combined, there's no one library to open, so the title isn't a link.
                rows.Add(new HomeRowDto(combine ? LayoutEndpoints.CombinedRowId(first.Type) : $"recent-{first.Id}", title, "poster",
                    await LatestUnwatchedOnceAsync(topLevel.Where(i => ids.Contains(i.LibraryId)), movies, me, ct),
                    ids.Count == 1 ? $"/library/{first.Id}?sort=added" : null));
            }

            // Rows switched off in Home & browse aren't worked out at all.
            bool On(string id) => LayoutEndpoints.IsOn(homeLayout.Home, id);

            // Rows ranked by critics' and audiences' scores aren't for children, who aren't shown scores.
            if (!kids && On("top-movies"))
            {
                rows.Add(new HomeRowDto("top-movies", Loc.T("Top 10 movies in your library"), "top10",
                    await TopRated(titles.Where(i => i.Kind == MediaKind.Movie)).Take(10).Summaries(me).ToListAsync(ct)));
            }

            if (!kids && On("top-shows"))
            {
                rows.Add(new HomeRowDto("top-shows", Loc.T("Top 10 shows in your library"), "top10",
                    await TopRated(titles.Where(i => i.Kind == MediaKind.Series)).Take(10).Summaries(me).ToListAsync(ct)));
            }

            // Music this profile has been playing, and the newest albums, when it can see a music library at all.
            var musicLibraries = libraries.Where(l => l.Type == LibraryType.Music).ToList();
            if (musicLibraries.Count > 0)
            {
                rows.AddRange(await MusicDiscovery.RowsAsync(db, cache, me, null, RowSize, ct, On));
                // The row opens the library when there's only one to open.
                var link = musicLibraries.Count == 1 ? $"/library/{musicLibraries[0].Id}?view=albums&sort=added" : null;
                if (On("music-new"))
                {
                    rows.Add(new HomeRowDto("music-new", Loc.T("New albums"), "poster", await MusicDiscovery.NewAlbumsAsync(db, me, null, RowSize, ct), link));
                }
            }

            // Audiobooks: where this profile is in its books, what's next in its series, and what's new.
            var bookLibraries = libraries.Where(l => l.Type == LibraryType.Audiobooks).Select(l => l.Id).ToList();
            if (bookLibraries.Count > 0)
            {
                // Books in progress are in the Continue row instead, when it holds them.
                rows.AddRange(await Books.BookRows.HomeAsync(db, bookLibraries, me, RowSize, continueRow: listenBooks.Count == 0, ct, On));
            }

            // "Because you watched": share genres and cast with the latest thing finished.
            var lastWatched = await states.Where(p => p.Watched && (p.MediaItem!.Kind == MediaKind.Movie || p.MediaItem.Kind == MediaKind.Episode)).OrderByDescending(p => p.LastPlayedAt)
                .Select(p => p.MediaItem!.Kind == MediaKind.Episode ? p.MediaItem.Parent!.Parent! : p.MediaItem)
                .FirstOrDefaultAsync(ct);
            if (lastWatched is not null && On("because"))
            {
                var similar = await SimilarAsync(db, lastWatched.Id, me, ct);
                if (similar.Count >= 4)
                {
                    rows.Add(new HomeRowDto("because", Loc.T("Because you watched {title}", new { title = lastWatched.Title }), "poster", similar));
                }
            }

            // A few genre rows, rotating daily so the home screen doesn't go stale.
            var genres = !On("genres") ? [] : await db.Genres.Select(g => new { g.Name, Count = g.Items.Count(i => i.ParentId == null) })
                .Where(g => g.Count >= 12).OrderByDescending(g => g.Count).Take(12).ToListAsync(ct);
            var day = DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;
            foreach (var genre in genres.OrderBy(g => DailyKey($"{me}:{g.Name}", day)).Take(3))
            {
                var picks = await titles.Where(i => i.Genres.Any(g => g.Name == genre.Name) && !i.PlaybackStates.Any(p => p.UserId == me && p.Watched))
                    .OrderByDescending(i => i.CommunityRating).Take(RowSize).Summaries(me).ToListAsync(ct);
                rows.Add(new HomeRowDto($"genre-{genre.Name}", genre.Name, "poster", picks, $"/discover?genre={Uri.EscapeDataString(genre.Name)}"));
            }

            if (!kids && On("gems"))
            {
                rows.Add(new HomeRowDto("gems", Loc.T("Highly rated, not yet watched"), "poster",
                    await TopRated(unwatchedMovies).Skip(10).Take(RowSize).Summaries(me).ToListAsync(ct)));
            }

            // Featured: well-rated things with full artwork, unseen first, a new handful daily.
            var rotation = await FeaturedAsync(db, titles, me, day, ct);
            (rotation, var resume) = await LeadWithContinueWatchingAsync(db, me, continueWatching, rotation, ct);
            var overviews = await OverviewsAsync(db, rotation, ct);
            var resumes = await ResumesAsync(db, me, rotation, resume, ct);
            // Sequential: these share the DbContext with the queries above, which isn't thread-safe.
            // Coming soon is a bonus; the home page must render even if it fails.
            List<UpcomingDto> upcoming = [];
            var downloading = 0;
            // Switched off in Settings: don't ask Sonarr and Radarr at all.
            if (LayoutEndpoints.IsOn(homeLayout.Home, "upcoming"))
            {
                try
                {
                    upcoming = (await UpcomingEndpoints.UpcomingAsync(10, options, arr, cache, db, AppLinks.None, ct)).Where(u => !u.Available && u.Date >= DateTime.UtcNow.AddHours(-12)).Take(16).ToList().For(profile);
                    downloading = (await UpcomingEndpoints.DownloadsAsync(options, arr, cache, db, AppLinks.None, ct)).Count;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    LogUpcomingFailed(services.GetRequiredService<ILoggerFactory>().CreateLogger("Flexarr.Home"), ex);
                }
            }

            // Collections chosen for Home (household ones and this profile's own); a kids profile has none.
            if (!db.ServesKids)
            {
                rows.AddRange(await Collections.CollectionEndpoints.HomeRowsAsync(db, profile, RowSize, ct));
            }

            // Coming soon is a row like the others (its titles travel in Upcoming), so it can be moved or switched off.
            rows.Add(new HomeRowDto("upcoming", Loc.T(Words.ComingSoon), "upcoming", []));
            // New podcast episodes: the apps fetch them; Home only says where they go. Built in, straight after Continue
            // watching (or first, without one), where the apps put it before the server placed it.
            if (libraries.Any(l => l.Type == LibraryType.Podcasts))
            {
                rows.Insert(rows.FindIndex(r => r.Id == "continue") + 1, new HomeRowDto(LayoutEndpoints.PodcastsRowId, Loc.T("New podcasts"), "podcasts", [], "/podcasts"));
            }

            var shown = rows.Where(r => r.HasContent || (r.Id == "upcoming" && upcoming.Count > 0) || r.Id == LayoutEndpoints.PodcastsRowId);
            // Placed by the film and TV libraries this profile can see, as its Home & browse places them.
            var placing = (await db.Libraries.OrderBy(l => l.Name).ToListAsync(ct))
                .Where(l => !(options.LiveTv?.Account is not null && RecordingsLibrary.Is(l)));
            var layout = LayoutEndpoints.WithPodcastsRow(LayoutEndpoints.WithWatchlistRow(LayoutEndpoints.ForCombining(homeLayout.Home, placing, homeLayout.CombineLibraries)));
            var arranged = LayoutEndpoints.Arrange(shown, layout);
            if (kids && arranged.FindIndex(r => r.Id == WatchAgainRow) is var at and >= 0)
            {
                // Home's layout doesn't know the row, which would put it last; it goes after Continue watching.
                var row = arranged[at];
                arranged.RemoveAt(at);
                arranged.Insert(arranged.FindIndex(r => r.Id == "continue") + 1, row);
            }

            var home = new HomeDto(rotation, overviews, arranged, upcoming, downloading, resume, resumes, PlacesPodcasts: true);
            HomeCache.Set(cache, homeKey, version, profileVersion, options, home, DateTime.UtcNow);
            return await Linked(home);
        }).WithTags("Discovery");

        api.MapGet("/home/continue", async (int? take, FlexarrDbContext db, CurrentProfile profile, CancellationToken ct) =>
            await ContinueWatchingAsync(db, profile.Id, Math.Clamp(take ?? 20, 1, 50), null, ct)).WithTags("Discovery");

        // Takes a title (a film, episode, audiobook or podcast episode) out of Continue Watching without marking it
        // watched (see PlaybackService).
        api.MapDelete("/home/continue/{id:guid}", async (Guid id, Playback.PlaybackService playback, CancellationToken ct) =>
            await playback.RemoveFromContinueWatchingAsync(id, ct) ? Results.NoContent() : Results.NotFound()).WithTags("Discovery");

        // A library's own home page: what you're watching in it, what's new, the best of it, and its main genres.
        api.MapGet("/libraries/{id:guid}/browse", async (Guid id, FlexarrDbContext db, CurrentProfile profile,
            Microsoft.Extensions.Options.IOptionsMonitor<Configuration.FlexarrOptions> options, Microsoft.Extensions.Caching.Memory.IMemoryCache cache, IServiceProvider services,
            CancellationToken ct) =>
        {
            if (await db.Libraries.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id, ct) is not { } library)
            {
                return Results.NotFound();
            }

            var me = profile.Id;
            var all = $"/library/{id}?view=all";
            // Podcasts have their own pages, and an audiobooks library its shelves (/book-shelves): the film and TV
            // rows below would look for episodes and use the Shows layout.
            if (library.Type is LibraryType.Podcasts or LibraryType.Audiobooks)
            {
                return Results.Ok(new HomeDto([], new Dictionary<Guid, string?>(), [], [], 0));
            }

            if (library.Type == LibraryType.Music)
            {
                // A music library's home: a hero led by the album played last (over its artist's fanart), then what
                // you've been playing and the newest albums.
                var musicLayout = (await LayoutEndpoints.ForProfileAsync(db, options.CurrentValue, me, ct)).Music;
                // Who this profile plays, worked out once for the rows and the hero.
                var artistPlays = await MusicDiscovery.ArtistPlaysAsync(db, me, id, ct);
                var musicRows = await MusicDiscovery.RowsAsync(db, cache, me, id, RowSize, ct, row => LayoutEndpoints.IsOn(musicLayout, row), artistPlays);
                if (LayoutEndpoints.IsOn(musicLayout, "recent"))
                {
                    // Its See all opens Albums, newest first (apps before 0.59 read just the sort, and open the artists).
                    musicRows.Add(new HomeRowDto("recent", Loc.T("New albums"), "poster", await MusicDiscovery.NewAlbumsAsync(db, me, id, RowSize, ct), $"/library/{id}?view=albums&sort=added"));
                }

                var (hero, heroResumes) = await MusicDiscovery.HeroAsync(db, me, id, ct, artistPlays);
                return Results.Ok(new HomeDto(hero, await OverviewsAsync(db, hero, ct), LayoutEndpoints.Arrange(musicRows.Where(r => r.HasContent), musicLayout), [], 0,
                    Resumes: heroResumes));
            }

            var movies = library.Type == LibraryType.Movies;
            var noun = movies ? "movies" : library.Type == LibraryType.HomeVideos ? "home" : "shows";
            var topLevel = db.MediaItems.Where(i => i.LibraryId == id && i.ParentId == null);
            var unwatched = topLevel.Where(i => !i.PlaybackStates.Any(p => p.UserId == me && p.Watched));
            var rows = new List<HomeRowDto>();
            var browseLayout = await LayoutEndpoints.ForProfileAsync(db, options.CurrentValue, me, ct);
            var layout = movies ? browseLayout.Movies : browseLayout.Shows;
            // Rows switched off aren't worked out at all.
            bool On(string row) => LayoutEndpoints.IsOn(layout, row);

            // Continue Watching, narrowed to this library (the hero leads with it either way).
            var continueWatching = await ContinueWatchingAsync(db, me, RowSize, id, ct);
            rows.Add(new HomeRowDto("continue", Loc.T(Words.ContinueWatching), "wide", continueWatching));

            if (On("recent"))
            {
                rows.Add(new HomeRowDto("recent", Loc.T("{kind, select, movies {Latest unwatched movies} home {Latest unwatched home videos} other {Latest unwatched shows}}", new { kind = noun }), "poster",
                    await InOrderAsync(topLevel, await LatestUnwatchedAsync(topLevel, movies, me, RowSize, ct), me, ct), $"{all}&sort=added"));
            }

            // Coming soon to this library: its titles travel in Upcoming, as on Home. A bonus, so Sonarr or Radarr
            // failing leaves it out rather than the page; switched off, they aren't asked at all.
            List<UpcomingDto> upcoming = [];
            if (On("upcoming") && library.Type is LibraryType.Movies or LibraryType.TvShows)
            {
                try
                {
                    var arr = services.GetRequiredService<Integrations.Arr.ArrClient>();
                    upcoming = (await UpcomingEndpoints.ForLibraryAsync(library, 10, options.CurrentValue, arr, cache, db, ct))
                        .Where(u => !u.Available && u.Date >= DateTime.UtcNow.AddHours(-12)).Take(16).ToList().For(profile);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    LogUpcomingFailed(services.GetRequiredService<ILoggerFactory>().CreateLogger("Flexarr.Home"), ex);
                }

                rows.Add(new HomeRowDto("upcoming", Loc.T(Words.ComingSoon), "upcoming", []));
            }

            if (On("top"))
            {
                rows.Add(new HomeRowDto("top", Loc.T("{kind, select, movies {Top 10 movies in {library}} home {Top 10 home videos in {library}} other {Top 10 shows in {library}}}", new { kind = noun, library = library.Name }), "top10", await TopRated(topLevel).Take(10).Summaries(me).ToListAsync(ct)));
            }

            if (On("released"))
            {
                rows.Add(new HomeRowDto("released", movies ? Loc.T("Newest releases") : Loc.T("Newest shows"), "poster",
                    await topLevel.Where(i => i.Year != null).OrderByDescending(i => i.Year).ThenByDescending(i => i.ReleaseDate).ThenByDescending(i => i.Popularity).Take(RowSize).Summaries(me).ToListAsync(ct), $"{all}&sort=year"));
            }

            if (On("gems") && movies)
            {
                rows.Add(new HomeRowDto("gems", Loc.T("Highly rated, not yet watched"), "poster", await TopRated(unwatched).Skip(10).Take(RowSize).Summaries(me).ToListAsync(ct), $"{all}&sort=rating"));
            }
            else if (On("gems"))
            {
                // Watched is recorded per episode, so a show counts as unwatched only if no episode has been started.
                var started = db.PlaybackStates.Where(p => p.UserId == me && p.MediaItem!.Kind == MediaKind.Episode).Select(p => p.MediaItem!.Parent!.ParentId).Distinct();
                rows.Add(new HomeRowDto("gems", Loc.T("Highly rated, not yet started"), "poster",
                    await TopRated(topLevel.Where(s => !started.Contains(s.Id))).Take(RowSize).Summaries(me).ToListAsync(ct)));
            }

            // The library's biggest genres, biggest first, unwatched and best-rated first within each.
            var genres = !On("genres") ? [] : await db.Genres.Select(g => new { g.Name, Count = g.Items.Count(i => i.LibraryId == id && i.ParentId == null) })
                .Where(g => g.Count >= 8).OrderByDescending(g => g.Count).Take(8).ToListAsync(ct);
            foreach (var genre in genres)
            {
                var picks = await TopRated(topLevel.Where(i => i.Genres.Any(g => g.Name == genre.Name)))
                    .ThenBy(i => i.PlaybackStates.Any(p => p.UserId == me && p.Watched)).Take(RowSize).Summaries(me).ToListAsync(ct);
                rows.Add(new HomeRowDto($"genre-{genre.Name}", genre.Name, "poster", picks, $"{all}&genre={Uri.EscapeDataString(genre.Name)}"));
            }

            var day = DateOnly.FromDateTime(DateTime.UtcNow).DayNumber;
            var rotation = await FeaturedAsync(db, topLevel, me, day, ct);
            (rotation, var resume) = await LeadWithContinueWatchingAsync(db, me, continueWatching, rotation, ct);
            var overviews = await OverviewsAsync(db, rotation, ct);
            var resumes = await ResumesAsync(db, me, rotation, resume, ct);

            var shown = rows.Where(r => r.Items.Count > 0 || (r.Id == "upcoming" && upcoming.Count > 0));
            return Results.Ok(new HomeDto(rotation, overviews, LayoutEndpoints.Arrange(shown, layout), upcoming, 0, resume, resumes));
        }).WithTags("Discovery");

        api.MapGet("/items/{id:guid}/similar", async (Guid id, FlexarrDbContext db, CurrentProfile profile, CancellationToken ct) =>
            await SimilarAsync(db, id, profile.Id, ct)).WithTags("Discovery");

        // Artist radio: a station of about fifty tracks seeded from an artist (or an album's artist). The same `seed`
        // gives the same station, so a client can offer "play it again"; without one, every station is new.
        api.MapGet("/items/{id:guid}/radio", async (Guid id, int? seed, FlexarrDbContext db, CurrentProfile profile, CancellationToken ct) =>
        {
            var item = await db.MediaItems.Where(i => i.Id == id).Select(i => new { i.Kind, i.ParentId }).FirstOrDefaultAsync(ct);
            var artistId = item switch
            {
                { Kind: MediaKind.Artist } => id,
                { Kind: MediaKind.Album, ParentId: { } artist } => artist,
                _ => (Guid?)null,
            };
            if (artistId is null)
            {
                return Results.NotFound();
            }

            var candidates = await MusicDiscovery.RadioCandidatesAsync(db, artistId.Value, profile.Id, ct);
            var picks = MusicDiscovery.PickRadio(artistId.Value, candidates, seed ?? Random.Shared.Next());
            return Results.Ok(await MusicDiscovery.InOrderAsync(db, picks, profile.Id, ct));
        }).WithTags("Discovery");

        api.MapGet("/search", async (string q, int? take, FlexarrDbContext db, CurrentProfile profile, Search.SearchIndex index, CancellationToken ct) =>
        {
            var term = q.Trim();
            if (term.Length == 0)
            {
                return new SearchResultsDto([], [], [], [], [], []);
            }

            var limit = Math.Clamp(take ?? 12, 1, 50);
            var contains = $"%{term.Replace("%", "", StringComparison.Ordinal).Replace("_", "", StringComparison.Ordinal)}%";
            var prefix = $"{term.Replace("%", "", StringComparison.Ordinal).Replace("_", "", StringComparison.Ordinal)}%";

            // Titles that start with the term rank above titles that merely contain it.
            var titles = await db.MediaItems
                // Podcasts have a search of their own (Apple's directory and the shows followed).
                .OnePerMatch(i => i.ParentId == null && i.Kind != MediaKind.Podcast && i.Kind != MediaKind.Audiobook
                    && (EF.Functions.Like(i.Title, contains) || (i.OriginalTitle != null && EF.Functions.Like(i.OriginalTitle, contains))))
                .OrderByDescending(i => EF.Functions.Like(i.Title, prefix) || EF.Functions.Like(i.SortTitle, prefix))
                .ThenByDescending(i => i.Popularity ?? i.CommunityRating)
                .Take(limit).Summaries(profile.Id).ToListAsync(ct);
            // Episodes, albums, tracks and books by name: in one pass over their names when few match, else with the
            // query each has below (each of which reads the names of its kind). Ties go by id, so a search always gives
            // the same answer.
            var named = await Search.NamedItems.FindAsync(db, contains, prefix, ct);
            var episodes = named is not null ? await MusicDiscovery.InOrderAsync(db, named.Episodes, profile.Id, ct)
                : await Search.NamedItems.Searched(db).OnePerMatch(i => i.Kind == MediaKind.Episode && EF.Functions.Like(i.Title, contains))
                .OrderByDescending(i => EF.Functions.Like(i.Title, prefix)).ThenBy(i => i.Id).Take(8).Summaries(profile.Id).ToListAsync(ct);
            // People in titles this profile may see: not those only in a hidden library, or only above its age limit.
            // Their names are matched in memory (the search index), and only the best few have their credits counted.
            var people = await PeopleNamedAsync(db, index, term.Replace("%", "", StringComparison.Ordinal).Replace("_", "", StringComparison.Ordinal), 8, ct);
            var genres = await db.Genres.Where(g => EF.Functions.Like(g.Name, contains)).Select(g => g.Name).Take(5).ToListAsync(ct);

            // Albums and tracks by name; their summaries carry the artist and borrow the album's cover.
            var albums = named is not null ? await MusicDiscovery.InOrderAsync(db, named.Albums, profile.Id, ct)
                : await Search.NamedItems.Searched(db).Where(i => i.Kind == MediaKind.Album && EF.Functions.Like(i.Title, contains))
                .OrderByDescending(i => EF.Functions.Like(i.Title, prefix)).ThenByDescending(i => i.Year).ThenBy(i => i.Id).Take(8).Summaries(profile.Id).ToListAsync(ct);
            var trackIds = named is not null
                ? await db.MediaItems.Where(i => named.Tracks.Contains(i.Id)).Select(i => new { i.Id, Album = i.Parent!.Title }).ToListAsync(ct)
                : await Search.NamedItems.Searched(db).Where(i => i.Kind == MediaKind.Track && EF.Functions.Like(i.Title, contains))
                .OrderByDescending(i => EF.Functions.Like(i.Title, prefix)).ThenBy(i => i.SortTitle).ThenBy(i => i.Id).Take(8)
                .Select(i => new { i.Id, Album = i.Parent!.Title }).ToListAsync(ct);
            var trackItems = await MusicDiscovery.InOrderAsync(db, named?.Tracks ?? trackIds.Select(t => t.Id), profile.Id, ct);
            var tracks = trackItems.Select(t => new SearchTrackDto(t, trackIds.First(x => x.Id == t.Id).Album)).ToList();

            // Books by their title or subtitle, and series by name, in libraries this profile can see.
            var books = named is not null ? await MusicDiscovery.InOrderAsync(db, named.Books, profile.Id, ct)
                : await Search.NamedItems.Searched(db).Where(i => i.Kind == MediaKind.Audiobook && i.MissingSince == null
                    && (EF.Functions.Like(i.Title, contains) || (i.Book!.Subtitle != null && EF.Functions.Like(i.Book.Subtitle, contains))))
                .OrderByDescending(i => EF.Functions.Like(i.Title, prefix) || EF.Functions.Like(i.SortTitle, prefix)).ThenBy(i => i.SortTitle).ThenBy(i => i.Id)
                .Take(8).Summaries(profile.Id).ToListAsync(ct);
            var series = await db.BookSeries.Where(s => EF.Functions.Like(s.Name, contains) && s.Entries.Any(e => db.MediaItems.Any(i => i.Id == e.BookId)))
                .OrderByDescending(s => EF.Functions.Like(s.Name, prefix)).ThenBy(s => s.SortName).Take(5)
                .Select(s => new Books.BookSeriesSearchDto(s.Id, s.Name, s.Entries.Count(e => db.MediaItems.Any(i => i.Id == e.BookId))))
                .ToListAsync(ct);

            // The database only finds the words as typed; top up with near misses ("breking bad", "amelie", "spiderman").
            titles.AddRange(await index.CloseItemsAsync(db, profile.Id, term, Search.SearchIndex.Group.Title, limit - titles.Count, titles, ct));
            books.AddRange(await index.CloseItemsAsync(db, profile.Id, term, Search.SearchIndex.Group.Book, 8 - books.Count, books, ct));
            albums.AddRange(await index.CloseItemsAsync(db, profile.Id, term, Search.SearchIndex.Group.Album, 8 - albums.Count, albums, ct));
            if (people.Count < 8)
            {
                var close = await index.FindAsync(db, term, Search.SearchIndex.Group.Person, 8 - people.Count, people.Select(p => p.Id).ToHashSet(), ct);
                var ids = close.Select(m => m.Id).ToList();
                var found = await PeopleSeenAsync(db, ids, ct);
                people.AddRange(found.OrderBy(p => ids.IndexOf(p.Id)));
            }

            if (genres.Count < 5)
            {
                var close = await index.FindAsync(db, term, Search.SearchIndex.Group.Genre, 5, new HashSet<Guid>(), ct);
                genres.AddRange(close.Select(m => m.Name).Where(n => !genres.Contains(n)).Take(5 - genres.Count));
            }

            // Where each genre lives: films and shows by their title, music by its albums (whose genres the Genres view
            // counts), books by the book. The biggest library first, so a genre in two opens the fuller one.
            var genreLibraries = genres.Count == 0 ? [] : (await db.MediaItems
                    .Where(i => (i.ParentId == null && (i.Kind == MediaKind.Movie || i.Kind == MediaKind.Series || i.Kind == MediaKind.Audiobook))
                        || i.Kind == MediaKind.Album)
                    .SelectMany(i => i.Genres, (i, g) => new { g.Name, i.LibraryId })
                    .Where(x => genres.Contains(x.Name))
                    .GroupBy(x => new { x.Name, x.LibraryId })
                    .Select(g => new { g.Key.Name, g.Key.LibraryId, Count = g.Count() })
                    .ToListAsync(ct))
                .Join(await db.Libraries.Select(l => new { l.Id, l.Name, l.Type }).ToListAsync(ct), g => g.LibraryId, l => l.Id,
                    (g, l) => new SearchGenreDto(g.Name, l.Id, l.Name, l.Type, g.Count))
                .OrderBy(g => genres.IndexOf(g.Name)).ThenByDescending(g => g.Count)
                .ToList();

            return new SearchResultsDto(titles, episodes, people, genres, albums, tracks, books, series, genreLibraries);
        }).WithTags("Discovery");

        api.MapGet("/genres", async (FlexarrDbContext db, CancellationToken ct) =>
        {
            var genres = await db.Genres
                .Select(g => new
                {
                    g.Name,
                    Movies = g.Items.Count(i => i.Kind == MediaKind.Movie),
                    Shows = g.Items.Count(i => i.Kind == MediaKind.Series),
                    Candidates = g.Items.Where(i => i.BackdropUrl != null && i.CommunityRating != null)
                        .OrderByDescending(i => i.CommunityRating).ThenByDescending(i => i.Popularity)
                        .Select(i => new { i.Id, i.MetadataUpdatedAt, i.ArtworkChangedAt }).Take(12).ToList(),
                })
                .Where(g => g.Movies + g.Shows > 0)
                .OrderByDescending(g => g.Movies + g.Shows)
                .ToListAsync(ct);

            // Each genre gets its own cover: big genres share most titles, so skip ones already used.
            var used = new HashSet<Guid>();
            return genres.Select(g =>
            {
                var cover = g.Candidates.FirstOrDefault(c => used.Add(c.Id)) ?? g.Candidates.FirstOrDefault();
                return new GenreDto(g.Name, g.Movies, g.Shows,
                    cover is null ? null : ArtworkUrls.For(cover.Id, ArtworkUrls.Version(cover.MetadataUpdatedAt, cover.ArtworkChangedAt), false, true, false, false).Backdrop);
            }).ToList();
        }).WithTags("Discovery");

        api.MapGet("/genres/{name}/items", async (string name, string? kind, int? skip, int? take, FlexarrDbContext db, CurrentProfile profile, CancellationToken ct) =>
        {
            // A name with a slash ("Action/Adventure", from a hand-written .nfo) arrives as one segment with the slash
            // still encoded: ASP.NET Core decodes everything in a path but that.
            name = name.Replace("%2F", "/", StringComparison.OrdinalIgnoreCase);
            var query = db.MediaItems.OnePerMatch(i => i.ParentId == null && i.Genres.Any(g => g.Name == name));
            if (Enum.TryParse<MediaKind>(kind, ignoreCase: true, out var k))
            {
                query = query.Where(i => i.Kind == k);
            }

            var total = await query.CountAsync(ct);
            var items = await TopRated(query).Skip(Math.Max(0, skip ?? 0)).Take(Math.Clamp(take ?? 60, 1, 200)).Summaries(profile.Id).ToListAsync(ct);
            return new PagedDto<ItemSummaryDto>(total, items);
        }).WithTags("Discovery");

        return api;
    }

    /// <summary>Home's Watch again row, on kids profiles.</summary>
    public const string WatchAgainRow = "again";

    /// <summary>Films and shows the profile finished, the most recently watched first (a show by its latest episode).</summary>
    private static async Task<List<ItemSummaryDto>> WatchAgainAsync(FlexarrDbContext db, string profileId, CancellationToken ct)
    {
        var finished = await db.PlaybackStates.Where(p => p.UserId == profileId && p.Watched
                && (p.MediaItem!.Kind == MediaKind.Movie || p.MediaItem.Kind == MediaKind.Episode && p.MediaItem.Parent!.ParentId != null))
            .OrderByDescending(p => p.LastPlayedAt)
            .Select(p => p.MediaItem!.Kind == MediaKind.Episode ? p.MediaItem.Parent!.ParentId!.Value : p.MediaItemId)
            .Take(RowSize * 20).ToListAsync(ct);
        var ids = (await ItemQueries.OnePerTitleAsync(db, finished.Distinct().ToList(), ct)).Take(RowSize).ToList();
        var items = await db.MediaItems.Where(i => ids.Contains(i.Id)).Summaries(profileId).ToListAsync(ct);
        return [.. items.OrderBy(i => ids.IndexOf(i.Id))];
    }

    /// <summary>Partly watched items first, then the next episode of shows in progress, most recent first.</summary>
    /// <param name="libraryId">Only what's in this library (null for everything).</param>
    public static async Task<List<ItemSummaryDto>> ContinueWatchingAsync(FlexarrDbContext db, string profileId, int limit, Guid? libraryId, CancellationToken ct)
    {
        var order = (await ContinueWatchingOrderAsync(db, profileId, limit, libraryId, ct)).Select(x => x.Id).ToList();
        var items = await db.MediaItems.Where(i => order.Contains(i.Id)).Summaries(profileId).ToDictionaryAsync(i => i.Id, ct);
        return order.Where(items.ContainsKey).Select(id => items[id]).ToList();
    }

    /// <summary>What <see cref="ContinueWatchingAsync"/> lists, by id, with when each was last played (for an episode up next, its show).</summary>
    private static async Task<List<(Guid Id, DateTime At)>> ContinueWatchingOrderAsync(FlexarrDbContext db, string profileId, int limit, Guid? libraryId, CancellationToken ct)
    {
        var states = db.PlaybackStates.Where(p => p.UserId == profileId && (libraryId == null || p.MediaItem!.LibraryId == libraryId));
        // Films and episodes only: a track half played is music's business (its Recently played row), and a Play button
        // on an album in the hero would be a different thing from resuming a film.
        var inProgress = await states.Where(p => !p.Watched && p.PositionSeconds > 0 && (p.MediaItem!.Kind == MediaKind.Movie || p.MediaItem.Kind == MediaKind.Episode))
            // Watch state is on every copy of a title, so a linked one comes up once for each: twice as many, then one each.
            .OrderByDescending(p => p.LastPlayedAt).Take(limit * 2)
            .Select(p => new
            {
                p.MediaItemId, p.LastPlayedAt, Group = p.MediaItem!.LinkGroupId,
                SeriesId = p.MediaItem.Parent != null ? p.MediaItem.Parent.ParentId : null,
                SeriesGroup = p.MediaItem.Parent != null && p.MediaItem.Parent.Parent != null ? p.MediaItem.Parent.Parent.LinkGroupId : null,
            })
            .ToListAsync(ct);
        var started = inProgress.DistinctBy(p => p.Group ?? p.MediaItemId).Take(limit).ToList();

        var since = DateTime.UtcNow.AddDays(-90);
        var finished = await states.Where(p => p.Watched && p.LastPlayedAt > since && p.MediaItem!.Kind == MediaKind.Episode)
            .Select(p => new { p.LastPlayedAt, SeriesId = p.MediaItem!.Parent!.ParentId, SeriesGroup = p.MediaItem.Parent.Parent!.LinkGroupId })
            .ToListAsync(ct);
        var busy = started.Where(p => p.SeriesId is not null).Select(p => p.SeriesGroup ?? p.SeriesId).ToHashSet();
        // Shows taken out of the row stay out until an episode is played after that.
        var dismissed = await db.ContinueWatchingDismissals.Where(d => d.ProfileId == profileId).ToDictionaryAsync(d => d.SeriesId, d => d.DismissedAt, ct);
        var shows = finished.Where(p => p.SeriesId is not null && !busy.Contains(p.SeriesGroup ?? p.SeriesId))
            .GroupBy(p => p.SeriesGroup ?? p.SeriesId!.Value).Select(g => (SeriesId: g.First().SeriesId!.Value, At: g.Max(p => p.LastPlayedAt)))
            .Where(s => !dismissed.TryGetValue(s.SeriesId, out var at) || s.At > at)
            .OrderByDescending(s => s.At).Take(limit).ToList();

        // Every show's episodes in one query, rather than a few queries per show.
        var episodes = (await PlaybackService.EpisodesAsync(db, profileId, shows.Select(s => s.SeriesId).ToList(), ct)).ToLookup(e => e.SeriesId);
        var upNext = new List<(Guid Id, DateTime At)>();
        foreach (var (seriesId, at) in shows)
        {
            if (PlaybackService.UpNext(episodes[seriesId].ToList()) is { } next)
            {
                upNext.Add((next.Id, at));
            }
        }

        return started.Select(p => (Id: p.MediaItemId, At: p.LastPlayedAt)).Concat(upNext)
            .OrderByDescending(x => x.At).DistinctBy(x => x.Id).Take(limit).ToList();
    }

    /// <summary>What an app can open from the Continue row besides films and shows, from Home's ?listening= list.</summary>
    internal readonly record struct Listening(bool Books, bool Podcasts)
    {
        public bool Any => Books || Podcasts;

        /// <summary>A comma list ("books,podcasts"); values it doesn't know are ignored. Null when the app sent nothing.</summary>
        public static Listening? Parse(string? value)
        {
            if (value is null)
            {
                return null;
            }

            var kinds = value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            return new Listening(kinds.Contains("books", StringComparer.OrdinalIgnoreCase), kinds.Contains("podcasts", StringComparer.OrdinalIgnoreCase));
        }
    }

    /// <summary>
    /// Home's Continue row: films and shows as <see cref="ContinueWatchingAsync"/> has them, and the audiobooks and
    /// podcast episodes the profile is part way through in <paramref name="bookLibraries"/> and
    /// <paramref name="podcastLibraries"/> (those it can see, of the kinds the app asked for), all by when they were
    /// last played. Films and shows are worked out once, for the row and for the hero (<paramref name="Watching"/>).
    /// </summary>
    /// <returns>The films and shows alone (what the hero may resume), and the row.</returns>
    private static async Task<(List<ItemSummaryDto> Watching, List<ItemSummaryDto> Row)> ContinueWatchingOrListeningAsync(FlexarrDbContext db, string profileId, int limit,
        List<Guid> bookLibraries, List<Guid> podcastLibraries, CancellationToken ct)
    {
        var watching = await ContinueWatchingOrderAsync(db, profileId, limit, null, ct);
        var order = new List<(Guid Id, DateTime At)>(watching);
        if (bookLibraries.Count > 0)
        {
            order.AddRange(await LastPlayedAsync(db, Books.BookRows.Playable(db, bookLibraries), profileId, limit, ct));
        }

        if (podcastLibraries.Count > 0)
        {
            var episodes = db.MediaItems.Where(i => podcastLibraries.Contains(i.LibraryId) && i.Kind == MediaKind.PodcastEpisode);
            order.AddRange(await LastPlayedAsync(db, episodes, profileId, limit, ct));
        }

        var watchingIds = watching.Select(x => x.Id).ToList();
        var rowIds = order.OrderByDescending(x => x.At).Select(x => x.Id).Distinct().Take(limit).ToList();
        var wanted = watchingIds.Union(rowIds).ToList();
        var items = await db.MediaItems.Where(i => wanted.Contains(i.Id)).Summaries(profileId).ToDictionaryAsync(i => i.Id, ct);
        List<ItemSummaryDto> InOrder(List<Guid> ids) => [.. ids.Where(items.ContainsKey).Select(id => items[id])];
        return (InOrder(watchingIds), InOrder(rowIds));
    }

    /// <summary>
    /// Those of <paramref name="items"/> started and not finished (the rule of <see cref="Books.BookQueries.InProgress"/>),
    /// the latest played first. It starts from this profile's own places, newest first (the (UserId, LastPlayedAt)
    /// index), rather than from every item, which for podcasts would be every episode of every show.
    /// </summary>
    private static async Task<List<(Guid Id, DateTime At)>> LastPlayedAsync(FlexarrDbContext db, IQueryable<MediaItem> items, string profileId, int limit, CancellationToken ct)
    {
        var started = await db.PlaybackStates.Where(p => p.UserId == profileId && !p.Watched && p.PositionSeconds > 0 && items.Any(i => i.Id == p.MediaItemId))
            .OrderByDescending(p => p.LastPlayedAt).Take(limit)
            .Select(p => new { p.MediaItemId, p.LastPlayedAt }).ToListAsync(ct);
        return [.. started.Select(x => (x.MediaItemId, x.LastPlayedAt))];
    }

    /// <summary>Same kind, ranked by shared genres and cast, then rating.</summary>
    public static async Task<List<ItemSummaryDto>> SimilarAsync(FlexarrDbContext db, Guid id, string profileId, CancellationToken ct)
    {
        var source = await db.MediaItems.AsNoTracking().Where(i => i.Id == id)
            .Select(i => new { i.Kind, Group = i.LinkGroupId, Genres = i.Genres.Select(g => g.Id).ToList(), People = i.Credits.Where(c => c.Order < 10 || c.Role != CreditRole.Actor).Select(c => c.PersonId).ToList() })
            .FirstOrDefaultAsync(ct);
        if (source is null || source.Genres.Count == 0)
        {
            return [];
        }

        var ranked = await db.MediaItems
            .Where(i => i.ParentId == null && i.Kind == source.Kind && i.Id != id && i.Genres.Any(g => source.Genres.Contains(g.Id))
                && (source.Group == null || i.LinkGroupId != source.Group))
            .OnePerTitle()
            .Select(i => new
            {
                i.Id,
                Score = i.Genres.Count(g => source.Genres.Contains(g.Id)) * 2
                    + i.Credits.Count(c => source.People.Contains(c.PersonId)) * 3
                    + (i.CommunityRating ?? 5) / 2,
            })
            .OrderByDescending(x => x.Score).Take(RowSize).ToListAsync(ct);
        var order = ranked.Select(r => r.Id).ToList();
        var items = await db.MediaItems.Where(i => order.Contains(i.Id)).Summaries(profileId).ToDictionaryAsync(i => i.Id, ct);
        // A title a scan took away between the two queries is left out.
        return order.Where(items.ContainsKey).Select(o => items[o]).ToList();
    }

    /// <summary>
    /// Five well-rated titles with full artwork, a new handful each day. What this profile has seen (a film watched, a
    /// show with every episode watched) only fills in when there aren't enough of the rest, and titles with a clear
    /// logo come before those without. The order is a shuffle fixed for the profile and the day, so every device on
    /// a profile shows the same five. The ids are picked first, so only the five shown are summarised.
    /// </summary>
    private static async Task<List<ItemSummaryDto>> FeaturedAsync(FlexarrDbContext db, IQueryable<MediaItem> topLevel, string profileId, int day, CancellationToken ct)
    {
        var found = await topLevel.Where(i => i.BackdropUrl != null && i.Overview != null && i.CommunityRating >= 7.3)
            .Select(i => new
            {
                i.Id,
                Series = i.Kind == MediaKind.Series,
                Watched = i.Kind != MediaKind.Series && i.PlaybackStates.Any(p => p.UserId == profileId && p.Watched),
                HasLogo = i.LogoUrl != null,
            })
            .ToListAsync(ct);
        // A show can only be all seen if this profile has watched one of its episodes, so every episode is checked only
        // for those, not for every well-rated show in the library.
        var shows = found.Where(c => c.Series).Select(c => c.Id).ToList();
        var started = shows.Count == 0 ? [] : await db.PlaybackStates
            .Where(p => p.UserId == profileId && p.Watched && p.MediaItem!.Kind == MediaKind.Episode && p.MediaItem.Parent!.ParentId != null
                && shows.Contains(p.MediaItem.Parent.ParentId.Value))
            .Select(p => p.MediaItem!.Parent!.ParentId!.Value).Distinct().ToListAsync(ct);
        var seen = started.Count == 0 ? [] : (await topLevel.Where(i => started.Contains(i.Id)
                && !i.Children.SelectMany(s => s.Children).Any(e => !e.PlaybackStates.Any(p => p.UserId == profileId && p.Watched)))
            .Select(i => i.Id).ToListAsync(ct)).ToHashSet();
        var candidates = found.Select(c => new FeaturedCandidate(c.Id, c.Series ? seen.Contains(c.Id) : c.Watched, c.HasLogo));
        var picks = PickFeatured(candidates, profileId, day);
        var items = await topLevel.Where(i => picks.Contains(i.Id)).Summaries(profileId).ToDictionaryAsync(i => i.Id, ct);
        return picks.Where(items.ContainsKey).Select(id => items[id]).ToList();
    }

    /// <summary>A title the hero could feature: whether this profile has seen it all, and whether it has a clear logo.</summary>
    internal sealed record FeaturedCandidate(Guid Id, bool Seen, bool HasLogo);

    /// <summary>The five the hero shows on <paramref name="day"/> (a <see cref="DateOnly.DayNumber"/>): see <see cref="FeaturedAsync"/>.</summary>
    internal static List<Guid> PickFeatured(IEnumerable<FeaturedCandidate> candidates, string profileId, int day) =>
        candidates.OrderBy(c => c.Seen).ThenByDescending(c => c.HasLogo).ThenBy(c => DailyKey($"{profileId}:{c.Id:N}", day))
            .Take(5).Select(c => c.Id).ToList();

    /// <summary>
    /// A sort key that's the same for <paramref name="text"/> all day, on every run of the server, and unrelated to
    /// the next day's: FNV-1a over the text and the day, finished with SplitMix64 so neighbouring days scatter.
    /// (string.GetHashCode changes with each run, and XORing in the day only nudges the low bits.)
    /// </summary>
    internal static ulong DailyKey(string text, int day)
    {
        var hash = 14695981039346656037UL;
        foreach (var b in System.Text.Encoding.UTF8.GetBytes($"{text}#{day}"))
        {
            hash = (hash ^ b) * 1099511628211UL;
        }

        hash += 0x9E3779B97F4A7C15UL;
        hash = (hash ^ (hash >> 30)) * 0xBF58476D1CE4E5B9UL;
        hash = (hash ^ (hash >> 27)) * 0x94D049BB133111EBUL;
        return hash ^ (hash >> 31);
    }

    private static async Task<Dictionary<Guid, string?>> OverviewsAsync(FlexarrDbContext db, List<ItemSummaryDto> items, CancellationToken ct)
    {
        var ids = items.Select(i => i.Id).ToList();
        return await db.MediaItems.Where(i => ids.Contains(i.Id)).Select(i => new { i.Id, i.Overview }).ToDictionaryAsync(i => i.Id, i => i.Overview, ct);
    }

    /// <summary>

    /// Puts whatever you were last watching first in a hero rotation: the show for an episode, so the hero has its
    /// artwork. Returns the rotation and what its first title resumes (null if nothing is in progress).
    /// </summary>
    private static async Task<(List<ItemSummaryDto> Rotation, ItemSummaryDto? Resume)> LeadWithContinueWatchingAsync(
        FlexarrDbContext db, string profileId, List<ItemSummaryDto> continueWatching, List<ItemSummaryDto> rotation, CancellationToken ct)
    {
        if (continueWatching.Count == 0)
        {
            return (rotation, null);
        }

        var resume = continueWatching[0];

        var leadId = resume.Kind == MediaKind.Episode
            ? await db.MediaItems.Where(i => i.Id == resume.Id).Select(i => i.Parent!.ParentId).FirstOrDefaultAsync(ct)
            : resume.Id;
        if (leadId is not { } id || await db.MediaItems.Where(i => i.Id == id).Summaries(profileId).FirstOrDefaultAsync(ct) is not { } lead)
        {
            return (rotation, null);
        }

        // Not the lead again, whichever copy of it the rotation holds.
        var once = await ItemQueries.OnePerTitleAsync(db, [lead.Id, .. rotation.Select(r => r.Id)], ct);
        return ([lead, .. rotation.Where(r => r.Id != lead.Id && once.Contains(r.Id)).Take(4)], resume);
    }

    /// <summary>
    /// What each featured title picks up from, for the ones this profile has started: a film part watched, or for a
    /// show the episode part watched (the latest), else the one up next. <paramref name="lead"/> is what the first
    /// title already resumes, from Continue Watching.
    /// </summary>
    private static async Task<Dictionary<Guid, ItemSummaryDto>> ResumesAsync(
        FlexarrDbContext db, string profileId, List<ItemSummaryDto> rotation, ItemSummaryDto? lead, CancellationToken ct)
    {
        var ids = rotation.Select(i => i.Id).ToList();
        var states = db.PlaybackStates.Where(p => p.UserId == profileId && !p.Watched && p.PositionSeconds > 0);
        var films = await states.Where(p => p.MediaItem!.Kind == MediaKind.Movie && ids.Contains(p.MediaItemId)).Select(p => p.MediaItemId).ToListAsync(ct);
        var episodes = await states.Where(p => p.MediaItem!.Kind == MediaKind.Episode && p.MediaItem.Parent!.ParentId != null && ids.Contains(p.MediaItem.Parent.ParentId.Value))
            .Select(p => new { p.MediaItemId, SeriesId = p.MediaItem!.Parent!.ParentId!.Value, p.LastPlayedAt }).ToListAsync(ct);

        var picks = films.ToDictionary(id => id, id => id);
        foreach (var show in episodes.GroupBy(e => e.SeriesId))
        {
            picks[show.Key] = show.MaxBy(e => e.LastPlayedAt)!.MediaItemId;
        }

        var shows = rotation.Where(i => i.Kind == MediaKind.Series && !picks.ContainsKey(i.Id)).Select(i => i.Id).ToList();
        foreach (var show in (await PlaybackService.EpisodesAsync(db, profileId, shows, ct)).GroupBy(e => e.SeriesId))
        {
            if (PlaybackService.UpNext(show.ToList()) is { } next)
            {
                picks[show.Key] = next.Id;
            }
        }

        if (lead is not null && rotation.Count > 0)
        {
            picks[rotation[0].Id] = lead.Id;
        }

        var wanted = picks.Values.ToList();
        var items = await db.MediaItems.Where(i => wanted.Contains(i.Id)).Summaries(profileId).ToDictionaryAsync(i => i.Id, ct);
        return picks.Where(p => items.ContainsKey(p.Value)).ToDictionary(p => p.Key, p => items[p.Value]);
    }

    /// <summary>
    /// Newest first, leaving out what you've seen: films you've watched, and shows with no unwatched episodes. A show's
    /// newest unwatched episode bubbles it up, rather than listing every episode. Only unwatched: an episode's date
    /// added is its file's, so Sonarr upgrading one you've seen would otherwise bring an old show back to the front.
    /// The first <paramref name="take"/> ids, in order.
    /// </summary>
    private static async Task<List<Guid>> LatestUnwatchedAsync(IQueryable<MediaItem> topLevel, bool movies, string profileId, int take, CancellationToken ct)
    {
        if (movies)
        {
            return await topLevel.Where(i => i.Kind == MediaKind.Movie && !i.PlaybackStates.Any(p => p.UserId == profileId && p.Watched))
                .OrderByDescending(i => i.AddedAt).Take(take).Select(i => i.Id).ToListAsync(ct);
        }

        // Each show's newest episode of all is never older than its newest unwatched one. So shows are looked at newest
        // episode first, a few at a time, and the watched ones are only looked for in those: once the next show's newest
        // episode is older than the last of the best so far, no show further on can beat it. Seen most of the library
        // or not, the episodes aren't each checked against this profile's watch state.
        var newest = await topLevel.Select(i => new { i.Id, At = i.Children.SelectMany(s => s.Children).Max(e => (DateTime?)e.AddedAt) })
            .Where(x => x.At != null).OrderByDescending(x => x.At).ToListAsync(ct);
        var best = new List<(Guid Id, DateTime At, int Rank)>();
        const int batch = 50;
        for (var from = 0; from < newest.Count; from += batch)
        {
            if (best.Count >= take && newest[from].At < best[take - 1].At)
            {
                break;
            }

            var ids = newest.Skip(from).Take(batch).Select(x => x.Id).ToList();
            var unwatched = await topLevel.Where(i => ids.Contains(i.Id))
                .Select(i => new
                {
                    i.Id,
                    At = i.Children.SelectMany(s => s.Children).Where(e => !e.PlaybackStates.Any(p => p.UserId == profileId && p.Watched)).Max(e => (DateTime?)e.AddedAt),
                })
                .Where(x => x.At != null).ToListAsync(ct);
            // Ties keep the order the shows were looked at in.
            best = [.. best.Concat(unwatched.Select(x => (x.Id, x.At!.Value, from + ids.IndexOf(x.Id))))
                .OrderByDescending(x => x.Item2).ThenBy(x => x.Item3).Take(take)];
        }

        return [.. best.Select(x => x.Id)];
    }

    /// <summary>
    /// <see cref="LatestUnwatchedAsync"/> across libraries, with a title that's in two of them (an HD and a 4K copy) shown
    /// once: its newest copy.
    /// </summary>
    private static async Task<List<ItemSummaryDto>> LatestUnwatchedOnceAsync(IQueryable<MediaItem> topLevel, bool movies, string profileId, CancellationToken ct)
    {
        var order = await LatestUnwatchedAsync(topLevel, movies, profileId, RowSize * 3, ct);
        var known = await topLevel.Where(i => order.Contains(i.Id)).Select(i => new { i.Id, i.LinkGroupId, i.TmdbId, i.TvdbId, i.ImdbId }).ToDictionaryAsync(i => i.Id, ct);
        var newest = order.Where(known.ContainsKey).Select(id => known[id]);
        var ids = newest.DistinctBy(i => i.LinkGroupId is not null ? $"link:{i.LinkGroupId}" : i.TmdbId is not null ? $"tmdb:{i.TmdbId}" : i.TvdbId is not null ? $"tvdb:{i.TvdbId}" : i.ImdbId is not null ? $"imdb:{i.ImdbId}" : i.Id.ToString())
            .Take(RowSize).Select(i => i.Id).ToList();
        var items = await topLevel.Where(i => ids.Contains(i.Id)).Summaries(profileId).ToListAsync(ct);
        return [.. items.OrderBy(i => ids.IndexOf(i.Id))];
    }

    /// <summary>
    /// <paramref name="ids"/> as people this profile may see, each with the titles it's credited in that the profile can
    /// see (a title in two libraries counted once). Those with none it can see are left out. Each credit's title is
    /// looked up by its id: asking whether the id is in the list of every visible title (visible.Contains) had SQLite
    /// build that whole list first, once for each place it was asked.
    /// </summary>
    private static async Task<List<SearchPersonDto>> PeopleSeenAsync(FlexarrDbContext db, List<Guid> ids, CancellationToken ct)
    {
        var people = await db.People.Where(p => ids.Contains(p.Id))
            .Select(p => new SearchPersonDto(p.Id, p.Name, ArtworkUrls.Person(p.Id, p.ImageUrl != null, p.ImageChangedAt), p.Credits.Count(c => db.MediaItems.Any(i => i.Id == c.MediaItemId
                && (i.LinkGroupId == null || !i.LinkGroup!.Items.Any(o => o.Id.CompareTo(i.Id) < 0 && db.Credits.Any(x => x.PersonId == c.PersonId && x.MediaItemId == o.Id)))))))
            .ToListAsync(ct);
        return [.. people.Where(p => p.Credits > 0)];
    }

    /// <summary>
    /// The <paramref name="take"/> people whose names hold <paramref name="term"/>, those starting with it first, then
    /// by how many titles this profile can see them in. Names are matched in memory, and credits counted a few people
    /// at a time, most credited first: a person's credits in every library are never fewer than those this profile can
    /// see, so once the last of the best so far has at least as many as the next one has in all, no one further on
    /// can beat it.
    /// </summary>
    private static async Task<List<SearchPersonDto>> PeopleNamedAsync(FlexarrDbContext db, Search.SearchIndex index, string term, int take, CancellationToken ct)
    {
        var named = await index.ContainingAsync(db, term, Search.SearchIndex.Group.Person, ct);
        var best = new List<(SearchPersonDto Person, bool Starts, int Rank)>();
        const int batch = 24;
        for (var from = 0; from < named.Count; from += batch)
        {
            var next = named[from];
            if (best.Count >= take && best[take - 1] is var last && ((last.Starts && !next.Starts) || (last.Starts == next.Starts && last.Person.Credits >= next.Rank)))
            {
                break;
            }

            var chunk = named.Skip(from).Take(batch).ToList();
            var seen = (await PeopleSeenAsync(db, [.. chunk.Select(c => c.Id)], ct)).ToDictionary(p => p.Id);
            best = [.. best.Concat(chunk.Select((c, i) => (c, i)).Where(x => seen.ContainsKey(x.c.Id)).Select(x => (seen[x.c.Id], x.c.Starts, from + x.i)))
                .OrderByDescending(x => x.Item2).ThenByDescending(x => x.Item1.Credits).ThenBy(x => x.Item3).Take(take)];
        }

        return [.. best.Select(b => b.Person)];
    }

    /// <summary>The summaries of <paramref name="ids"/>, in that order.</summary>
    private static async Task<List<ItemSummaryDto>> InOrderAsync(IQueryable<MediaItem> items, List<Guid> ids, string profileId, CancellationToken ct)
    {
        var found = await items.Where(i => ids.Contains(i.Id)).Summaries(profileId).ToDictionaryAsync(i => i.Id, ct);
        return [.. ids.Where(found.ContainsKey).Select(id => found[id])];
    }

    /// <summary>Audience rating, nudged by critics where Rotten Tomatoes has a score.</summary>
    private static IOrderedQueryable<MediaItem> TopRated(IQueryable<MediaItem> query) =>
        query.Where(i => i.CommunityRating != null)
            .OrderByDescending(i => i.CommunityRating + (i.CriticRating == null ? 0 : (i.CriticRating.Value - 70) / 50.0))
            .ThenByDescending(i => i.Popularity);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Coming soon is unavailable")]
    private static partial void LogUpcomingFailed(ILogger logger, Exception exception);
}
