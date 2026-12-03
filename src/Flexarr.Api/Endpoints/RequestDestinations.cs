using Flexarr.Core.Data;
using Flexarr.Core.Libraries;
using Flexarr.Core.Localization;
using Flexarr.Core.Media;
using Flexarr.Core.Paths;
using Flexarr.Integrations.Arr;
using Microsoft.EntityFrameworkCore;

namespace Flexarr.Api.Endpoints;

/// <summary>A library requests can go to: one of the root folders of Seerr's Sonarr or Radarr, as Flexarr sees it.</summary>
/// <param name="IsDefault">Where Seerr adds this kind of title when it isn't told otherwise.</param>
public sealed record RequestDestination(Guid LibraryId, string Name, MediaKind Kind, SeerrDestination To, bool IsDefault);

/// <summary>A server Seerr sends one kind of request to, and its root folders.</summary>
public sealed record SeerrServer(MediaKind Kind, SeerrService Service, IReadOnlyList<SeerrRootFolder> RootFolders);

public static class RequestDestinations
{
    /// <summary>The film and TV libraries Seerr can add requests to, in the order Settings lists libraries.</summary>
    /// <remarks>Only libraries the database context shows: the current profile's, unless its filters are ignored.</remarks>
    /// <param name="only">Just this kind's libraries and servers, sparing Seerr (and the other kind's server) the rest.</param>
    public static async Task<IReadOnlyList<RequestDestination>> ListAsync(SeerrClient seerr, SeerrInstance instance, IReadOnlyList<PathMapping> mappings,
        IQueryable<Library> libraries, CancellationToken ct, MediaKind? only = null)
    {
        var types = only switch
        {
            MediaKind.Movie => new[] { LibraryType.Movies },
            MediaKind.Series => [LibraryType.TvShows],
            _ => [LibraryType.Movies, LibraryType.TvShows],
        };
        var candidates = await libraries.AsNoTracking().Include(l => l.Folders).Where(l => types.Contains(l.Type))
            .OrderBy(l => l.CreatedAt).ToListAsync(ct);
        if (candidates.Count == 0)
        {
            return [];
        }

        var servers = new List<SeerrServer>();
        foreach (var (kind, service) in new[] { (MediaKind.Series, "sonarr"), (MediaKind.Movie, "radarr") }.Where(k => only is null || k.Item1 == only))
        {
            // 4K servers hold second copies, which aren't what a profile chooses between.
            foreach (var server in (await seerr.ServicesAsync(instance, service, ct)).Where(s => !s.Is4k))
            {
                servers.Add(new SeerrServer(kind, server, await seerr.RootFoldersAsync(instance, service, server.Id, ct)));
            }
        }

        return Match(servers, mappings, candidates);
    }

    /// <summary>
    /// Pairs each film and TV library with the root folder it's in (Seerr's paths translated by the path mappings). A
    /// library two servers share goes to the default one.
    /// </summary>
    public static IReadOnlyList<RequestDestination> Match(IEnumerable<SeerrServer> servers, IReadOnlyList<PathMapping> mappings, IEnumerable<Library> libraries)
    {
        var folders = new Dictionary<(MediaKind, string), (SeerrDestination To, bool IsDefault)>();
        foreach (var server in servers.OrderByDescending(s => s.Service.IsDefault))
        {
            var active = server.Service.ActiveDirectory is { } directory ? PathComparison.Key(directory) : null;
            foreach (var root in server.RootFolders)
            {
                folders.TryAdd((server.Kind, PathComparison.Key(PathMapper.Map(root.Path, mappings))),
                    (new SeerrDestination(server.Service.Id, root.Path), server.Service.IsDefault && PathComparison.Key(root.Path) == active));
            }
        }

        var destinations = new List<RequestDestination>();
        foreach (var library in libraries.Where(l => !RecordingsLibrary.Is(l)))
        {
            var kind = library.Type switch
            {
                LibraryType.Movies => MediaKind.Movie,
                LibraryType.TvShows => MediaKind.Series,
                _ => (MediaKind?)null,
            };
            if (kind is not { } k)
            {
                continue;
            }

            // A library with several folders goes to the one Seerr adds to by default, if it's one of them.
            (SeerrDestination To, bool IsDefault)? match = null;
            foreach (var folder in library.Folders)
            {
                if (folders.TryGetValue((k, PathComparison.Key(folder.Path)), out var m) && (match is null || (m.IsDefault && !match.Value.IsDefault)))
                {
                    match = m;
                }
            }

            if (match is { } found)
            {
                destinations.Add(new RequestDestination(library.Id, library.Name, k, found.To, found.IsDefault));
            }
        }

        return destinations;
    }

    /// <summary>
    /// Where <paramref name="profileId"/>'s request for <paramref name="kind"/> goes, never a library hidden from it.
    /// Null leaves it to Seerr: its default is fine (the profile hides no library of the kind, or sees Seerr's default).
    /// </summary>
    /// <exception cref="NotRequestableException">The profile hides a library of the kind, and Seerr can't be shown to add
    /// anywhere it sees: its default might be the hidden one.</exception>
    public static async Task<SeerrDestination?> ForRequestAsync(SeerrClient seerr, SeerrInstance instance, IReadOnlyList<PathMapping> mappings, FlexarrDbContext db,
        string profileId, MediaKind kind, CancellationToken ct)
    {
        var chosen = await db.Profiles.AsNoTracking().Where(p => p.Id == profileId)
            .Select(p => kind == MediaKind.Movie ? p.RequestFilmsLibraryId : p.RequestShowsLibraryId).FirstOrDefaultAsync(ct);
        // Read for the profile itself rather than through the context's filter, which background work (a watchlist's
        // requests) doesn't set.
        var hidden = (await Profiles.LibraryVisibility.SeenByAsync(db, profileId, ct)).HiddenLibraryIds;
        var type = kind == MediaKind.Movie ? LibraryType.Movies : LibraryType.TvShows;
        var hidesSome = hidden.Count > 0 && await db.Libraries.IgnoreQueryFilters()
            .AnyAsync(l => l.Type == type && l.Name != RecordingsLibrary.Name && hidden.Contains(l.Id), ct);
        if (chosen is null && !hidesSome)
        {
            return null; // Nothing to steer clear of, and nothing chosen: Seerr's default, without asking it anything.
        }

        IReadOnlyList<RequestDestination> visible;
        try
        {
            visible = await ListAsync(seerr, instance, mappings, db.Libraries.IgnoreQueryFilters().Where(l => !hidden.Contains(l.Id)), ct, kind);
        }
        catch (Exception ex) when (ex is HttpRequestException || (ex is OperationCanceledException && !ct.IsCancellationRequested))
        {
            // Seerr's default, then, unless that could be a library the profile can't see.
            return hidesSome ? throw new NotRequestableException(Loc.T("Seerr didn’t say where it can add this, so it wasn’t asked for. Try again in a moment.")) : null;
        }

        var choice = Choose(visible, kind, chosen, hidesSome);
        return choice.Nowhere
            ? throw new NotRequestableException(kind == MediaKind.Movie
                ? Loc.T("None of your movie libraries is one of Radarr’s root folders, so this wasn’t asked for.")
                : Loc.T("None of your TV libraries is one of Sonarr’s root folders, so this wasn’t asked for."))
            : choice.To;
    }

    /// <summary>Where a request goes: <see cref="To"/>, or null for Seerr's default; or <see cref="Nowhere"/> the profile sees.</summary>
    public readonly record struct Choice(SeerrDestination? To, bool Nowhere = false);

    /// <summary>
    /// Of the destinations a profile sees, where its request for <paramref name="kind"/> goes: the library it chose, if
    /// it's still there. Otherwise Seerr's default (null), unless the profile hides a library of the kind
    /// (<paramref name="hidesSome"/>) and doesn't see the default; then the first it sees, or nowhere.
    /// </summary>
    public static Choice Choose(IReadOnlyList<RequestDestination> visible, MediaKind kind, Guid? chosen, bool hidesSome)
    {
        var ofKind = visible.Where(d => d.Kind == kind).ToList();
        var destination = ofKind.FirstOrDefault(d => d.LibraryId == chosen) ?? ofKind.FirstOrDefault(d => d.IsDefault);
        if (destination is null && hidesSome)
        {
            destination = ofKind.FirstOrDefault();
            if (destination is null)
            {
                return new Choice(null, Nowhere: true);
            }
        }

        return new Choice(destination is { IsDefault: false } ? destination.To : null);
    }
}
