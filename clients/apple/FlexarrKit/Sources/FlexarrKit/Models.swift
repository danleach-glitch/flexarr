import Foundation

// Swift mirrors of `frontend/src/api/types.ts`. JSON is camelCase, enums are strings and
// timestamps are ISO 8601 (see `FlexarrDate`). Calendar dates (`releaseDate`, `airDate`)
// stay as "yyyy-MM-dd" strings because they have no time zone.

// MARK: - Enums

/// A string enum that decodes unknown server values to `.unknown` instead of failing,
/// so a newer server never breaks an older app.
public protocol ForwardCompatibleEnum: RawRepresentable, Codable, Sendable, Hashable where RawValue == String {
    static var unknown: Self { get }
}

extension ForwardCompatibleEnum {
    public init(from decoder: Decoder) throws {
        let raw = try decoder.singleValueContainer().decode(String.self)
        self = Self(rawValue: raw) ?? .unknown
    }
}

public enum LibraryType: String, ForwardCompatibleEnum {
    case movies = "Movies", tvShows = "TvShows", music = "Music", podcasts = "Podcasts", homeVideos = "HomeVideos"
    /// Absent from servers before 0.58.
    case audiobooks = "Audiobooks"
    case unknown
}

public enum MediaKind: String, ForwardCompatibleEnum {
    case movie = "Movie", series = "Series", season = "Season", episode = "Episode"
    case artist = "Artist", album = "Album", track = "Track"
    case podcast = "Podcast", podcastEpisode = "PodcastEpisode"
    /// A book in an audiobooks library: its files play back to back as one timeline. Absent from servers before 0.58.
    case audiobook = "Audiobook"
    case unknown

    /// An artist, album or track: listened to, not watched, so the music screens and player take it.
    public var isMusic: Bool {
        switch self {
        case .artist, .album, .track: true
        default: false
        }
    }

    /// A podcast or one of its episodes: these have screens and a player of their own (see `Podcast`).
    public var isPodcast: Bool { self == .podcast || self == .podcastEpisode }
}

public enum VideoRange: String, ForwardCompatibleEnum {
    case sdr = "Sdr", hdr10 = "Hdr10", hlg = "Hlg", dolbyVision = "DolbyVision", unknown
}

public enum StreamType: String, ForwardCompatibleEnum {
    case video = "Video", audio = "Audio", subtitle = "Subtitle", unknown
}

public enum CreditRole: String, ForwardCompatibleEnum {
    case actor = "Actor", director = "Director", writer = "Writer", producer = "Producer", creator = "Creator"
    /// Books' credits. Absent from servers before 0.58.
    case author = "Author", narrator = "Narrator", translator = "Translator"
    case unknown
}

public enum PlaybackMethod: String, ForwardCompatibleEnum {
    case directPlay = "DirectPlay", transcode = "Transcode", unknown
}

public enum MarkerType: String, ForwardCompatibleEnum {
    case intro = "Intro", recap = "Recap", credits = "Credits", unknown
}

public enum HomeRowStyle: String, ForwardCompatibleEnum {
    case poster, wide, top10
    /// The items are tracks (most played, say): shown as tracks that play, not titles that open.
    case tracks
    /// The profile's playlists; `items` is empty, the playlists come from `GET /playlists`.
    case playlists
    /// The profile's favourite TV channels with what's on; `items` is empty, the channels are in `channels`.
    case live
    /// The profile's daily music mixes ("Made for you"); `items` is empty, the mixes are in `mixes`.
    case mixes
    /// Coming soon; `items` is empty, what's coming is in `Home.upcoming`.
    case upcoming
    case unknown
}

// MARK: - System

public struct SystemStatus: Codable, Sendable, Equatable {
    public let appName: String
    public let version: String
    public let osDescription: String
    public let runtimeVersion: String
    public let startTime: Date
    /// The server's address for away from home (over Tailscale), once remote access is turned on. Absent from
    /// servers older than 0.21.
    public var remoteUrl: URL?
    /// Whether the server's owner has turned on error reports (to Sentry) for the apps. Absent from older servers,
    /// which means off.
    public var errorReports: ErrorReportSetting?
    /// The server's own random id, which `FlexarrClient.serverId(at:)` asks another address for before the app sends
    /// its sign-in there. Absent from servers before 0.55.
    public var serverId: String? = nil
    /// What the server is called: the name its admin gave it, or its machine's name. Absent from servers before 0.61.
    public var serverName: String? = nil
    /// Whether an admin chose `serverName` (rather than it being the machine's name): a family guest is shown "Dan's
    /// Flexarr" until then. Absent from servers before 0.61.
    public var serverNamed: Bool? = nil
    /// True when `remoteUrl` is absent because remote access is off; false when it's absent because Tailscale on the
    /// server couldn't say just now (starting after a restart, say): the address kept from before stays. Absent from
    /// servers before 0.67.1, whose missing `remoteUrl` is taken the same way.
    public var remoteAccessOff: Bool? = nil

    /// The name to show on this sign-in: a guest only sees one an admin chose.
    public func serverName(forGuest guest: Bool) -> String? {
        guest && serverNamed == false ? nil : serverName
    }
}

/// The server's error-report switch, which the apps follow: off unless the owner turned it on.
public struct ErrorReportSetting: Codable, Sendable, Equatable {
    public var enabled: Bool
    /// A random id for the server, not tied to anything else: the only "user" an error report carries.
    public var installId: String?

    public init(enabled: Bool, installId: String? = nil) {
        self.enabled = enabled
        self.installId = installId
    }
}

// MARK: - Libraries

public struct ScanStatus: Codable, Sendable, Hashable {
    public let path: String
    public let total: Int
    public let processed: Int
}

public struct Library: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let name: String
    public let type: LibraryType
    public let folders: [String]
    public let itemCount: Int
    public let lastScannedAt: Date?
    public let scan: ScanStatus?
}

public struct GenreCount: Codable, Sendable, Hashable {
    public let name: String
    public let count: Int
    /// A backdrop from one of the library's titles in the genre. Absent from servers before 0.54.
    public var backdrop: String? = nil
    /// An audiobooks library's genre: up to three of its books' covers, newest first, for its tile. Absent from
    /// servers before 0.58 and from films' and shows' genres.
    public var covers: [String]? = nil
}

public struct Paged<T: Codable & Sendable>: Codable, Sendable {
    public let total: Int
    public let items: [T]
}

/// Sort orders accepted by `GET /libraries/{id}/items`.
public enum LibrarySort: String, CaseIterable, Sendable, Identifiable {
    case title = ""
    case added
    case year
    case rating

    public var id: String { rawValue }

    public var label: String {
        switch self {
        case .title: t(Words.sortAToZ)
        case .added: t(Words.recentlyAdded)
        case .year: t(Words.year)
        case .rating: t(Words.rating)
        }
    }
}

// MARK: - Items

public struct Artwork: Codable, Sendable, Hashable {
    public let poster: String?
    public let backdrop: String?
    public let logo: String?
    public let thumb: String?

    public init(poster: String? = nil, backdrop: String? = nil, logo: String? = nil, thumb: String? = nil) {
        self.poster = poster
        self.backdrop = backdrop
        self.logo = logo
        self.thumb = thumb
    }
}

public struct UserData: Codable, Sendable, Hashable {
    public let positionSeconds: Double
    public let watched: Bool
    public let playCount: Int
    public let lastPlayedAt: Date?
    public let unwatchedCount: Int?
}

public struct ItemSummary: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let libraryId: String
    public let parentId: String?
    public let kind: MediaKind
    public let title: String
    public let year: Int?
    public let seasonNumber: Int?
    public let episodeNumber: Int?
    public let episodeNumberEnd: Int?
    public let airDate: String?
    public let childCount: Int
    public let durationSeconds: Double?
    public let resolution: String?
    public let addedAt: Date
    public let artwork: Artwork
    public let accentColor: String?
    public let communityRating: Double?
    public let criticRating: Double?
    public let contentRating: String?
    public let runtimeMinutes: Int?
    public let releaseDate: String?
    public let userData: UserData
    /// The show for episodes and seasons; the artist for tracks and albums.
    public let seriesTitle: String?
    /// Tracks only. Absent from servers before music.
    public var discNumber: Int? = nil
    public var trackNumber: Int? = nil
    /// The show's id for episodes and seasons, the artist's for tracks and albums. Absent from servers before it existed.
    public var seriesId: String? = nil
    /// Tracks only: the track's own artist when it isn't the album's (a compilation's tracks, a featured artist).
    public var trackArtist: String? = nil
    /// In a home video library: a "series" is a folder, its "seasons" the folders in it and its "episodes" videos,
    /// all known by name rather than number. Absent from servers before home videos.
    public var homeVideo: Bool? = nil
    /// A book's authors, narrator, series and length. Absent from servers before 0.58.
    public var book: BookSummary? = nil
    /// IMDb's rating out of 10, for movies and shows. Absent from servers before 0.59.
    public var imdbRating: Double? = nil
    /// The Rotten Tomatoes critics' score and its tomato. Absent from servers before 0.59 (`criticRating` has the number).
    public var rottenTomatoes: RottenTomatoes? = nil
}

/// Rotten Tomatoes' tomato for a critics' score. `unknown` (a newer server's) is read from the score instead.
public enum RottenTomatoesState: String, ForwardCompatibleEnum {
    case fresh = "Fresh", rotten = "Rotten", certifiedFresh = "CertifiedFresh"
    case unknown
}

/// A Rotten Tomatoes critics' score, percent, and its tomato.
public struct RottenTomatoes: Codable, Sendable, Hashable {
    public let score: Int
    public let state: RottenTomatoesState

    public init(score: Int, state: RottenTomatoesState) {
        self.score = score
        self.state = state
    }
}

/// One line of a track's lyrics; `time` (seconds into the track) is set throughout synced lyrics and never otherwise.
public struct LyricLine: Codable, Sendable, Hashable {
    public let time: Double?
    public let text: String

    public init(time: Double?, text: String) {
        self.time = time
        self.text = text
    }
}

/// A track's lyrics: synced to the music when every line has a time, otherwise plain text.
public struct Lyrics: Codable, Sendable, Hashable {
    public let synced: Bool
    public let lines: [LyricLine]

    public init(synced: Bool, lines: [LyricLine]) {
        self.synced = synced
        self.lines = lines
    }
}

public struct MediaStream: Codable, Sendable, Hashable {
    public let index: Int
    public let type: StreamType
    public let codec: String
    public let profile: String?
    public let language: String?
    public let title: String?
    public let isDefault: Bool
    public let isForced: Bool
    public let width: Int?
    public let height: Int?
    public let channels: Int?
}

public struct MediaFile: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let path: String
    public let size: Int64
    public let container: String?
    public let durationSeconds: Double?
    public let bitrate: Int?
    public let videoCodec: String?
    public let width: Int?
    public let height: Int?
    public let videoRange: VideoRange
    public let audioCodec: String?
    public let audioChannels: Int?
    public let probeError: String?
    public let streams: [MediaStream]
    /// HDR10+ scene-by-scene metadata on top of the HDR10. Absent from servers before 0.53.
    public var hdr10Plus: Bool? = nil
}

public struct Credit: Codable, Sendable, Hashable {
    public let personId: String
    public let name: String
    public let role: CreditRole
    public let character: String?
    public let image: String?
}

/// One of a title's versions: a file, in this copy of the title or another of its copies.
public struct TitleVersion: Codable, Sendable, Hashable, Identifiable {
    public let fileId: String
    /// "4K HDR", "1080p".
    public let label: String
    /// "Director's Cut", from the file's name.
    public let edition: String?
    public let durationSeconds: Double?
    public let size: Int64
    /// The profile's remembered choice.
    public let chosen: Bool
    /// What the file holds.
    public var videoCodec: String? = nil
    public var audioCodec: String? = nil
    public var audioChannels: Int? = nil

    public var id: String { fileId }

    public init(fileId: String, label: String, edition: String? = nil, durationSeconds: Double? = nil, size: Int64 = 0, chosen: Bool = false) {
        self.fileId = fileId
        self.label = label
        self.edition = edition
        self.durationSeconds = durationSeconds
        self.size = size
        self.chosen = chosen
    }

    /// What it's called in the list: its label, then its cut and its length where those tell it from the others.
    public func name(among all: [TitleVersion]) -> String {
        let lengths = all.compactMap(\.durationSeconds).filter { $0 > 0 }
        // The server's rule for one cut (VersionRules): within 5% or a minute, whichever is more.
        let differ = lengths.contains { a in lengths.contains { b in abs(a - b) > max(60, 0.05 * max(a, b)) } }
        let parts = [label, edition, differ ? durationSeconds.flatMap(Format.runtime(seconds:)) : nil].compactMap { $0 }.filter { !$0.isEmpty }
        return parts.isEmpty ? formatBytes(size) : parts.joined(separator: ", ")
    }
}

public struct ItemDetail: Codable, Sendable {
    public let item: ItemSummary
    public let path: String?
    public let originalTitle: String?
    public let overview: String?
    public let studio: String?
    public let status: String?
    public let trailerYouTubeId: String?
    public let genres: [String]
    public let tvdbId: String?
    public let tmdbId: String?
    public let imdbId: String?
    public let ancestors: [ItemSummary]
    public let children: [ItemSummary]
    public let credits: [Credit]
    public let files: [MediaFile]
    /// Overviews of `children`, keyed by child id (seasons carry their episodes' overviews here).
    public let childOverviews: [String: String?]
    /// Subtitles can be found for it through the server's Bazarr (a film or episode Sonarr or Radarr manage, with a
    /// file), for `subtitleTargetId`. Absent from servers before 0.53.
    public var canSearchSubtitles: Bool? = nil
    /// A film's or episode's versions to choose from, best first, with two or more. Absent from servers before 0.64.
    public var versions: [TitleVersion]? = nil
    /// The copies of a linked title this profile can see, itself included. Absent from servers before 0.64.
    public var copyIds: [String]? = nil
    /// For a film or show, whether it's on the profile's watchlist. Absent from servers before 0.56 (no watchlist there).
    public var onWatchlist: Bool? = nil
    /// A book's edition, series, chapters and bookmarks. Absent from servers before 0.58.
    public var book: BookDetail? = nil
}

public struct PersonCredit: Codable, Sendable, Hashable {
    public let item: ItemSummary
    public let role: CreditRole
    public let character: String?
}

public struct Person: Codable, Sendable, Identifiable {
    public let id: String
    public let name: String
    public let image: String?
    public let credits: [PersonCredit]
    /// An author's or narrator's biography. Absent from servers before 0.58.
    public var biography: String? = nil
}

extension ItemSummary {
    /// Whether this is the same episode as `other`, whichever linked copy each came from.
    public func isSameEpisode(as other: ItemSummary?) -> Bool {
        guard let other else { return false }
        if id == other.id { return true }
        guard kind == .episode, other.kind == .episode, seasonNumber == other.seasonNumber else { return false }
        if let episodeNumber { return episodeNumber == other.episodeNumber }
        return airDate != nil && airDate == other.airDate
    }
}

extension ItemDetail {
    /// The version the page describes: the one chosen, or else the best.
    public var shownVersion: TitleVersion? { versions?.first(where: \.chosen) ?? versions?.first }

    /// The file subtitles are found for: the version chosen, or else this copy's best file.
    public var subtitleTargetId: String? { versions?.first(where: \.chosen)?.fileId ?? files.first?.id }
}

// MARK: - Home and search

/// What an app can play from Home's Continue watching row besides films and episodes (`home(listening:)`).
public enum ContinueListeningKind: String, Sendable, Hashable, CaseIterable {
    case books, podcasts
}

extension ItemSummary {
    /// An audiobook or podcast episode: listened to in the audio player, with square art.
    public var isListening: Bool { kind == .audiobook || kind == .podcastEpisode }

    /// Beneath a book's or episode's title: its author, or its podcast.
    public var listeningSubtitle: String? {
        switch kind {
        case .audiobook: bookAuthors
        case .podcastEpisode: seriesTitle
        default: nil
        }
    }
}

public struct HomeRow: Codable, Sendable, Identifiable, Hashable {
    public let id: String
    public let title: String
    public let style: HomeRowStyle
    public let items: [ItemSummary]
    public let link: String?
    /// A `playlists` row's content (`items` is empty then). Absent from servers before playlists.
    public var playlists: [PlaylistSummary]? = nil
    /// A `live` row's channels (`items` is empty then). Absent from servers before Live TV.
    public var channels: [LiveChannel]? = nil
    /// A `mixes` row's content (`items` is empty then).
    public var mixes: [MixSummary]? = nil

    /// Whether there's anything to show: a row of items, of playlists, of mixes or of channels. A row of none would be a
    /// bare heading.
    public var hasContent: Bool {
        !items.isEmpty || !(playlists ?? []).isEmpty || !(mixes ?? []).isEmpty || !(channels ?? []).isEmpty
    }

    /// The id of Home's empty row that marks where the app's New podcasts row goes (`Home.placesPodcasts`).
    public static let podcastsRowId = "podcasts-new"
}

// MARK: - Playlists

/// One of the profile's music playlists, as a list shows it.
public struct PlaylistSummary: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let name: String
    public let trackCount: Int
    public let durationSeconds: Double
    /// Up to four of its tracks' album covers, first tracks first, for a mosaic.
    public let covers: [String]
    /// A cover chosen for it, shown instead of the mosaic.
    public let cover: String?
    public let createdAt: Date
    public let updatedAt: Date

    /// "12 tracks".
    public var trackCountLabel: String { t("{count, plural, one {# track} other {# tracks}}", ["count": trackCount]) }
}

/// One of the profile's daily music mixes ("Made for you"): the same all day, new tomorrow, so an id from yesterday is
/// simply not found.
public struct MixSummary: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let name: String
    public let description: String
    /// Up to four of its tracks' album covers, for a mosaic.
    public let covers: [String]
    public let trackCount: Int
}

public struct MixDetail: Codable, Sendable {
    public let summary: MixSummary
    public let tracks: [ItemSummary]
}

/// A place in a playlist: the entry (what's moved or removed) and the track in it.
public struct PlaylistTrack: Codable, Sendable, Hashable, Identifiable {
    public let entryId: Int
    public let track: ItemSummary

    public var id: Int { entryId }
}

public struct PlaylistDetail: Codable, Sendable {
    public let summary: PlaylistSummary
    public let tracks: [PlaylistTrack]
}

/// Something Sonarr or Radarr expects soon: an episode airing or a film coming out.
public struct UpcomingItem: Codable, Sendable, Identifiable, Hashable {
    public let id: String
    public let kind: MediaKind
    public let title: String
    /// The show, for an episode.
    public var seriesTitle: String? = nil
    public var seasonNumber: Int? = nil
    public var episodeNumber: Int? = nil
    public let date: Date
    /// "Airs", "In cinemas", "Digital release" and the like.
    public let when: String
    public var poster: String? = nil
    public var still: String? = nil
    /// The title in the library, when it's there already (a show with a new episode).
    public var libraryItemId: String? = nil
    public var download: UpcomingDownload? = nil
    /// The episode's or film's overview. Optional: not every server sends it.
    public var overview: String? = nil
    /// In the library and ready to watch. Optional: not every server sends it.
    public var available: Bool? = nil
    /// The Sonarr or Radarr it comes from, by name. Absent from older servers.
    public var source: String? = nil
    /// Its page in that app's web UI. Absent from older servers.
    public var manageUrl: String? = nil
    /// On Home's Coming soon row, a show's episodes on one day come as the first of them: how many, and the last
    /// one's season and number. Absent from servers before 0.69, and for a single episode.
    public var episodeCount: Int? = nil
    public var lastSeasonNumber: Int? = nil
    public var lastEpisodeNumber: Int? = nil

    public init(id: String, kind: MediaKind, title: String, seriesTitle: String? = nil, seasonNumber: Int? = nil, episodeNumber: Int? = nil,
                date: Date, when: String, poster: String? = nil, still: String? = nil, libraryItemId: String? = nil, download: UpcomingDownload? = nil) {
        self.id = id
        self.kind = kind
        self.title = title
        self.seriesTitle = seriesTitle
        self.seasonNumber = seasonNumber
        self.episodeNumber = episodeNumber
        self.date = date
        self.when = when
        self.poster = poster
        self.still = still
        self.libraryItemId = libraryItemId
        self.download = download
    }
}

/// How far a download of something coming has got.
public struct UpcomingDownload: Codable, Sendable, Hashable {
    /// 0 to 1.
    public let progress: Double
}

public struct Home: Codable, Sendable {
    public let featured: [ItemSummary]
    public let overviews: [String: String?]
    public let rows: [HomeRow]
    /// What the first featured title resumes (the episode, for a show), when it's from Continue Watching.
    public var resume: ItemSummary? = nil
    /// What each part-played featured title resumes, by its id. Absent from servers before 0.53. For a music library's
    /// album (from 0.59): the track to carry on from, at its place when it was left half way, else from the start
    /// (the next track after one heard through).
    public var resumes: [String: ItemSummary]? = nil
    /// Whether `rows` places the New podcasts row: an empty `HomeRow.podcastsRowId` row where the app puts its own row
    /// of new episodes, left out when the profile switched it off. Absent from servers before 0.58, where the app
    /// puts it after Continue watching itself.
    public var placesPodcasts: Bool? = nil
    /// What Coming soon shows: episodes airing, films coming out. Empty when the row is switched off.
    public var upcoming: [UpcomingItem]? = nil
    /// How many downloads Sonarr and Radarr have under way, for Coming soon's heading.
    public var downloading: Int? = nil

    public func overview(for id: String) -> String? {
        overviews[id] ?? nil
    }

    /// What a featured title's Play picks up from, when it's been started: the film itself, or a show's episode.
    public func resuming(_ item: ItemSummary) -> ItemSummary? {
        if let resumes { return resumes[item.id] }
        return item.id == featured.first?.id ? resume : nil
    }
}

public struct PersonSummary: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let name: String
    public let image: String?
    public let credits: Int
}

public struct SearchResults: Codable, Sendable {
    public let titles: [ItemSummary]
    public let episodes: [ItemSummary]
    public let people: [PersonSummary]
    public let genres: [String]
    /// Audiobooks (not in `titles`) and their series. Absent from servers before 0.58.
    public var books: [ItemSummary]? = nil
    public var bookSeries: [BookSeriesSearchResult]? = nil
    /// Albums by name; artists are among `titles`. Servers from 0.57 on send it; optional as the apps read it only
    /// from 0.59.
    public var albums: [ItemSummary]? = nil

    /// Films and shows, without the artists `titles` also holds.
    public var films: [ItemSummary] { titles.filter { $0.kind != .artist } }
    public var artists: [ItemSummary] { titles.filter { $0.kind == .artist } }

    public var isEmpty: Bool { titles.isEmpty && episodes.isEmpty && people.isEmpty && (books ?? []).isEmpty && (bookSeries ?? []).isEmpty && (albums ?? []).isEmpty }
}

/// The profile's last few searches and the titles opened from them, newest first, shared by all its devices.
/// Servers before 0.56 don't keep them.
public struct RecentSearches: Codable, Sendable {
    public let queries: [String]
    public let items: [ItemSummary]

    public init(queries: [String] = [], items: [ItemSummary] = []) {
        self.queries = queries
        self.items = items
    }

    public var isEmpty: Bool { queries.isEmpty && items.isEmpty }
}

// MARK: - Playback

public struct DeviceProfile: Codable, Sendable, Hashable {
    public var client: String
    public var containers: [String]
    public var videoCodecs: [String]
    public var audioCodecs: [String]
    public var hdr: Bool
    public var maxHeight: Int
    public var maxAudioChannels: Int
    public var maxBitrate: Int
    /// Converted streams come as fragmented MP4, which carries lossless FLAC and Dolby Atmos (servers before 0.17
    /// ignore it and send MPEG-TS).
    public var fmp4: Bool?
    /// The display shows Dolby Vision (so profile 5, which has no HDR10 underneath, can be sent as it is).
    public var dolbyVision: Bool?
    /// The display shows HDR10 and HLG as they are right now (an Apple TV on a fixed Dolby Vision output doesn't).
    public var hdr10: Bool?
    public var hlg: Bool?
    /// The player demuxes the file itself (AetherEngine): any audio track, and picture subtitles drawn by it.
    public var selectsTracksItself: Bool?
    /// The player can play a file's sound later (`delaysAudio`) or earlier (`advancesAudio`) than its picture by itself,
    /// so the server leaves a file's audio offset to it. Otherwise the server's stream moves the sound. Servers before
    /// 0.53 ignore them.
    public var delaysAudio: Bool? = nil
    public var advancesAudio: Bool? = nil

    public init(client: String, containers: [String], videoCodecs: [String], audioCodecs: [String],
                hdr: Bool, maxHeight: Int, maxAudioChannels: Int, maxBitrate: Int, fmp4: Bool? = nil, dolbyVision: Bool? = nil,
                hdr10: Bool? = nil, hlg: Bool? = nil, selectsTracksItself: Bool? = nil) {
        self.client = client
        self.containers = containers
        self.videoCodecs = videoCodecs
        self.audioCodecs = audioCodecs
        self.hdr = hdr
        self.maxHeight = maxHeight
        self.maxAudioChannels = maxAudioChannels
        self.maxBitrate = maxBitrate
        self.fmp4 = fmp4
        self.dolbyVision = dolbyVision
        self.hdr10 = hdr10
        self.hlg = hlg
        self.selectsTracksItself = selectsTracksItself
    }

    /// What AVPlayer on Apple TV can direct play. Anything else comes as HLS in fragmented MP4: H.264 and HEVC video as
    /// it is (HDR and Dolby Vision kept), Dolby Digital Plus with its Atmos, and TrueHD, DTS and the like as lossless
    /// FLAC, up to 7.1.
    public static func tvOS(hdr: Bool, dolbyVision: Bool = false, hdr10: Bool? = nil, hlg: Bool? = nil) -> DeviceProfile {
        DeviceProfile(
            client: "tvos",
            containers: ["mp4"],
            videoCodecs: ["h264", "hevc"],
            audioCodecs: ["aac", "ac3", "eac3", "mp3", "flac", "alac"],
            hdr: hdr,
            maxHeight: 2160,
            maxAudioChannels: 8,
            maxBitrate: 0,
            fmp4: true,
            dolbyVision: dolbyVision,
            hdr10: hdr10,
            hlg: hlg
        )
    }

    /// What AetherEngine plays as it is on the device (experimental): the common containers, every codec it decodes
    /// in hardware or software, and every audio codec it carries, so the server sends the file rather than a stream.
    public static func engine(client: String, hdr: Bool, dolbyVision: Bool, hdr10: Bool?, hlg: Bool?) -> DeviceProfile {
        var profile = DeviceProfile(
            client: client,
            containers: ["mp4", "m4v", "mov", "mkv", "webm", "avi", "mpegts", "ts", "wmv", "flv"],
            videoCodecs: ["h264", "hevc", "av1", "vp9", "mpeg4", "mpeg2video", "vc1", "msmpeg4v3", "wmv3", "h263"],
            audioCodecs: ["aac", "ac3", "eac3", "mp3", "mp2", "flac", "alac", "truehd", "dts", "opus", "vorbis", "pcm_s16le", "pcm_s24le", "pcm_s32le", "wmav2", "wmapro"],
            hdr: hdr,
            maxHeight: 2160,
            maxAudioChannels: 8,
            maxBitrate: 0,
            fmp4: true,
            dolbyVision: dolbyVision,
            hdr10: hdr10,
            hlg: hlg,
            selectsTracksItself: true
        )
        // The engine moves the sound either way itself (up to two seconds), so the file comes as it is.
        profile.delaysAudio = true
        profile.advancesAudio = true
        return profile
    }

    /// What AVPlayer on iPhone and iPad can direct play: the same formats as Apple TV (AVPlayer mixes surround
    /// down for headphones and speakers, and passes it on over AirPlay).
    public static func iOS(hdr: Bool, dolbyVision: Bool = false, hdr10: Bool? = nil, hlg: Bool? = nil) -> DeviceProfile {
        var profile = tvOS(hdr: hdr, dolbyVision: dolbyVision, hdr10: hdr10, hlg: hlg)
        profile.client = "ios"
        return profile
    }
}

public struct PlaybackRequest: Codable, Sendable, Hashable {
    public var itemId: String
    public var profile: DeviceProfile
    public var fileId: String?
    public var audioStreamIndex: Int?
    public var subtitleKey: String?
    public var maxBitrate: Int?
    public var maxHeight: Int?
    /// Omit to let the server pick the resume point; 0 starts from the beginning.
    public var startPositionSeconds: Double?
    public var forceTranscode: Bool?
    /// This player's previous session, which the new one takes over from (only that one ends).
    public var replacesSessionId: String?
    /// With a show's id, a random episode starts; with an episode's, its `next` is a random one.
    public var shuffle: Bool?
    /// Getting a title ready before Play (the next episode, a page being looked at): conversion starts now, and it
    /// never ends another screen.
    public var prepare: Bool?
    /// The listener's dialogue boost and night mode, for the server to apply when it converts the sound (the player
    /// can't shape a stream it doesn't decode). Servers before 0.56 ignore it.
    public var sound: PlaybackSound?
    /// A name for this device ("Dan's iPhone"), for a book's "Jump to where you were on …". Servers before 0.58 ignore it.
    public var deviceName: String? = nil
    /// How fast media reaches this device lately, in bits per second: away from home the server converts a file that
    /// needs more to fit (docs/fast-start.md). Servers before 0.59 ignore it.
    public var measuredBitrate: Int? = nil
    /// The file as it is (the Quality menu's Original): no cap away from home, no ladder. Servers before 0.67 ignore it.
    public var original: Bool? = nil

    public init(itemId: String, profile: DeviceProfile, fileId: String? = nil, audioStreamIndex: Int? = nil,
                subtitleKey: String? = nil, maxBitrate: Int? = nil, maxHeight: Int? = nil,
                startPositionSeconds: Double? = nil, forceTranscode: Bool? = nil, replacesSessionId: String? = nil,
                shuffle: Bool? = nil) {
        self.shuffle = shuffle
        self.itemId = itemId
        self.profile = profile
        self.fileId = fileId
        self.audioStreamIndex = audioStreamIndex
        self.subtitleKey = subtitleKey
        self.maxBitrate = maxBitrate
        self.maxHeight = maxHeight
        self.startPositionSeconds = startPositionSeconds
        self.forceTranscode = forceTranscode
        self.replacesSessionId = replacesSessionId
    }
}

/// How the listener wants the sound shaped: what the server does to a stream it converts.
public struct PlaybackSound: Codable, Sendable, Hashable {
    /// Surround folded down to this many channels (the speakers in the room); nil leaves it as it is.
    public var maxChannels: Int?
    public var dialogueBoostDb: Double
    public var night: Bool

    public init(maxChannels: Int? = nil, dialogueBoostDb: Double, night: Bool) {
        self.maxChannels = maxChannels
        self.dialogueBoostDb = dialogueBoostDb
        self.night = night
    }
}

public struct AudioTrack: Codable, Sendable, Hashable {
    public let index: Int
    public let label: String
    public let codec: String
    public let language: String?
    public let channels: Int?
    public let isDefault: Bool
}

public struct SubtitleTrack: Codable, Sendable, Hashable {
    public let key: String
    public let label: String
    public let codec: String
    public let language: String?
    public let isForced: Bool
    public let isDefault: Bool
    public let isText: Bool
    public let url: String?
    /// A subtitle file beside the video (rather than one inside it): only these can be re-synced. Absent from servers
    /// before 0.53.
    public var isExternal: Bool? = nil
}

public struct Marker: Codable, Sendable, Hashable {
    public let type: MarkerType
    public let start: Double
    public let end: Double

    public init(type: MarkerType, start: Double, end: Double) {
        self.type = type
        self.start = start
        self.end = end
    }
}

public struct PlaybackInfo: Codable, Sendable {
    public let sessionId: String
    public let method: PlaybackMethod
    /// Relative to the server; resolve with `FlexarrClient.url(for:)`. Needs no API key.
    public let url: String
    public let reasons: [String]
    public let durationSeconds: Double
    /// Where to start: the resume point, or what the request asked for.
    public let startPositionSeconds: Double
    public let fileId: String
    public let audioTracks: [AudioTrack]
    public let selectedAudioIndex: Int?
    public let subtitles: [SubtitleTrack]
    public let selectedSubtitleKey: String?
    public let subtitleBurnedIn: Bool
    public let markers: [Marker]
    public let item: ItemSummary
    public let ancestors: [ItemSummary]
    public let next: ItemSummary?
    public let transcodeSummary: String?
    /// Playing a shuffle: `next` is a random episode. Absent from servers before shuffle.
    public let shuffle: Bool?
    /// The profile's auto-play and skip preferences. Absent from servers before they existed.
    public let preferences: PlaybackPreferences?
    /// This title's subtitles are shown this many seconds later (earlier when negative). The server shifts them.
    public var subtitleDelaySeconds: Double? = nil
    /// The episode before this one, in order: nil on shuffle, for the first episode, and from servers before it existed.
    public var previous: ItemSummary? = nil
    /// A short one-way hash of `sessionId`, for logs: the same playback can be found in the app's and the server's
    /// logs without either holding the session id, which is the stream URLs' credential. Absent from older servers.
    public var playbackId: String? = nil
    /// The file's sound is out of sync by this much: played this many seconds later (earlier when negative), for the
    /// whole household. Absent from servers before 0.53 (which can't move it).
    public var audioDelaySeconds: Double? = nil
    /// The server's stream already has the sound moved by `audioDelaySeconds`, so the player mustn't move it again.
    /// Absent from servers before 0.53.
    public var audioDelayInStream: Bool? = nil
    /// The speed this profile watches the show at (nil: normal). Absent from servers before 0.53.
    public var speed: Double? = nil

    /// The server keeps audio offsets and show speeds (0.53 and later).
    public var hasPlayerControls: Bool { audioDelaySeconds != nil }

    /// The server can find subtitles for this title (through Bazarr), and re-sync the ones beside its file. Absent from
    /// servers before 0.53.
    public var canSearchSubtitles: Bool? = nil
    /// The server shaped this stream's sound as `PlaybackRequest.sound` asked (dialogue boost, night mode). Absent
    /// from servers before 0.56, which can't.
    public var soundShaped: Bool? = nil
    /// A book's files on its timeline, chapters, bookmarks and place. Absent from servers before 0.58.
    public var book: BookManifest? = nil
    /// The stream is the ladder (several qualities the player moves between by itself), so the app doesn't step
    /// down or up itself. Absent from servers before 0.67.
    public var adaptive: Bool? = nil
    /// The file's average bitrate in bits per second. Absent from servers before 0.67.
    public var fileBitrate: Int? = nil
}

/// A file's scrubbing previews: sheets of `columns` × `rows` thumbnails, one every `interval` seconds.
public struct TrickplayManifest: Codable, Sendable, Hashable {
    public let interval: Int
    public let width: Int
    public let height: Int
    public let columns: Int
    public let rows: Int
    public let count: Int
    public let sheets: Int

    public init(interval: Int, width: Int, height: Int, columns: Int, rows: Int, count: Int, sheets: Int) {
        self.interval = interval
        self.width = width
        self.height = height
        self.columns = columns
        self.rows = rows
        self.count = count
        self.sheets = sheets
    }

    /// Which sheet holds the thumbnail for `seconds`, and its top-left corner on it (in pixels; each is `width` × `height`).
    public func thumbnail(at seconds: Double) -> (sheet: Int, x: Int, y: Int)? {
        guard interval > 0, columns > 0, rows > 0, count > 0, seconds.isFinite else { return nil }
        let index = min(count - 1, max(0, Int(seconds) / interval))
        let perSheet = columns * rows
        let cell = index % perSheet
        return (index / perSheet, (cell % columns) * width, (cell / columns) * height)
    }
}

/// How a profile likes to watch: auto-play the next episode, and what to skip without asking.
public struct PlaybackPreferences: Codable, Sendable, Hashable {
    public var autoPlayNext: Bool
    public var skipIntros: Bool
    public var skipRecaps: Bool
    public var skipCredits: Bool
    /// Absent from servers before subtitle sizes; left out when saving, the server keeps the profile's own.
    public var subtitleSize: SubtitleSize?
    /// How high subtitles sit over the picture. Absent from servers before 0.53; left out when saving, it's kept.
    public var subtitlePosition: SubtitlePosition?
    /// In films wider than the screen, subtitles go in the black bar below the picture. Absent from servers before 0.53.
    public var subtitlesInBlackBars: Bool?
    /// Audiobooks and podcast episodes in progress join Home's Continue watching row (on unless switched off).
    /// Absent from servers before 0.58; left out when saving, it's kept.
    public var listeningInContinue: Bool? = nil

    public init(autoPlayNext: Bool = true, skipIntros: Bool = false, skipRecaps: Bool = false, skipCredits: Bool = false,
                subtitleSize: SubtitleSize? = nil, subtitlePosition: SubtitlePosition? = nil, subtitlesInBlackBars: Bool? = nil,
                listeningInContinue: Bool? = nil) {
        self.autoPlayNext = autoPlayNext
        self.skipIntros = skipIntros
        self.skipRecaps = skipRecaps
        self.skipCredits = skipCredits
        self.subtitleSize = subtitleSize
        self.subtitlePosition = subtitlePosition
        self.subtitlesInBlackBars = subtitlesInBlackBars
        self.listeningInContinue = listeningInContinue
    }

    /// Where this profile wants subtitles drawn.
    public var subtitlePlacement: SubtitlePlacement {
        SubtitlePlacement(position: subtitlePosition ?? .bottom, inBlackBars: subtitlesInBlackBars ?? false)
    }

    /// What a profile starts with, and what's assumed from a server that doesn't say.
    public static let standard = PlaybackPreferences()

    private enum CodingKeys: String, CodingKey {
        case autoPlayNext, skipIntros, skipRecaps, skipCredits, subtitleSize, subtitlePosition, subtitlesInBlackBars, listeningInContinue
    }

    /// A size or position from a newer server, read here as `unknown`, is left out (the server keeps the profile's own)
    /// rather than sent back as "unknown", which the server refuses.
    public func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        try container.encode(autoPlayNext, forKey: .autoPlayNext)
        try container.encode(skipIntros, forKey: .skipIntros)
        try container.encode(skipRecaps, forKey: .skipRecaps)
        try container.encode(skipCredits, forKey: .skipCredits)
        try container.encodeIfPresent(subtitleSize.flatMap { $0 == .unknown ? nil : $0 }, forKey: .subtitleSize)
        try container.encodeIfPresent(subtitlePosition.flatMap { $0 == .unknown ? nil : $0 }, forKey: .subtitlePosition)
        try container.encodeIfPresent(subtitlesInBlackBars, forKey: .subtitlesInBlackBars)
        try container.encodeIfPresent(listeningInContinue, forKey: .listeningInContinue)
    }
}

struct ProgressReport: Codable, Sendable {
    let positionSeconds: Double
    let paused: Bool
    let ended: Bool
    // What a remote on another device needs (see `RemoteReport`); left out when nil.
    var rate: Double?
    var prompt: PlayerPrompt?
    var hasNext: Bool?
    var tracks: PlayerTracks?
    var sound: DeviceSound?
}

/// What a player tells remotes about itself along with its progress: its speed, the button over the picture, whether
/// there's a next episode and, when they've changed since the last report, its tracks and sound settings.
public struct RemoteReport: Sendable, Hashable {
    public var rate: Double
    public var prompt: PlayerPrompt?
    public var hasNext: Bool
    /// Only when changed since the last report (the server keeps the last).
    public var tracks: PlayerTracks?
    /// Only when changed since the last report.
    public var sound: DeviceSound?

    public init(rate: Double, prompt: PlayerPrompt?, hasNext: Bool, tracks: PlayerTracks? = nil, sound: DeviceSound? = nil) {
        self.rate = rate
        self.prompt = prompt
        self.hasNext = hasNext
        self.tracks = tracks
        self.sound = sound
    }
}

/// Always sends `fileId`: null goes back to the automatic pick.
struct VersionRequest: Encodable, Sendable {
    let fileId: String?

    enum CodingKeys: String, CodingKey { case fileId }

    func encode(to encoder: Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        try container.encode(fileId, forKey: .fileId)
    }
}

struct WatchedRequest: Codable, Sendable {
    let watched: Bool
}

// MARK: - Pairing

/// A code for connecting this device: shown on screen (and as a QR code) for someone to approve.
public struct PairingStart: Decodable, Sendable, Equatable {
    /// The device's secret handle for polling; never shown.
    public let id: String
    /// What a person approves, e.g. "K7M-Q4X".
    public let code: String
    public let expiresAt: Date
}

/// GET /setup: a new server that nobody has set up in a browser yet.
public struct SetupStatus: Decodable, Sendable, Equatable {
    public let open: Bool
    /// Setting up asks for the code in the server's log. Absent from servers before 0.52, which don't.
    public var codeRequired: Bool? = nil
    /// The server's id, as `SystemStatus.serverId`; anyone may ask for it. Absent from servers before 0.55.
    public var serverId: String? = nil
    /// Asked with a challenge, the answer showing the server holds the app's key (see `ServerProof`). Absent from
    /// servers before 0.67.
    public var proof: String? = nil
}

public struct PairingStatus: Decodable, Sendable, Equatable {
    /// "waiting", "approved" or "expired".
    public let status: String
    /// Set once, when approved: this Apple TV's own token, sent as the API key from then on.
    public let apiKey: String?
    /// With "expired": the main profile chose "Don't allow". Absent from servers before 0.56.
    public var declined: Bool? = nil
}

struct PairingStartBody: Encodable {
    let deviceName: String
    let stopsWhenDeclined: Bool
}

/// A device showing a code, asking to connect: what the main profile's phone asks about (the command stream's
/// `pairing` event, and `GET /pairing/waiting`). Servers before 0.56 send none.
public struct PairingRequest: Decodable, Sendable, Hashable, Identifiable {
    /// The code on the device's screen, e.g. "K7M-Q4X": what the person checks before allowing it.
    public let code: String
    /// What the device calls itself ("Living room").
    public let deviceName: String
    public let expiresAt: Date
    /// The address it asked from, when the server knows it.
    public var requestedFrom: String? = nil
    /// The network it asked over: "Local", "Tailscale", or something else.
    public var zone: String? = nil
    /// What kind of device it is, when its app says. Absent from servers before 0.56 and for apps that don't say.
    public var deviceType: DeviceType? = nil
    /// The device asking again by itself just after "Don't allow": listed, so it can still be allowed, but not asked
    /// about. Absent from servers before 0.56.
    public var turnedAway: Bool? = nil

    public var id: String { code }

    /// Whether to ask about it (a prompt, a notification) rather than only list it.
    public var asks: Bool { turnedAway != true }

    public init(code: String, deviceName: String, expiresAt: Date, requestedFrom: String? = nil, zone: String? = nil,
                deviceType: DeviceType? = nil, turnedAway: Bool? = nil) {
        self.code = code
        self.deviceName = deviceName
        self.expiresAt = expiresAt
        self.requestedFrom = requestedFrom
        self.zone = zone
        self.deviceType = deviceType
        self.turnedAway = turnedAway
    }
}

/// What kind of device an app runs on, as it tells the server (`X-Flexarr-Device`).
public enum DeviceType: String, ForwardCompatibleEnum {
    case appleTv = "AppleTv", iPhone = "IPhone", iPad = "IPad"
    case androidPhone = "AndroidPhone", androidTablet = "AndroidTablet", androidTv = "AndroidTv", mac = "Mac", unknown
}

/// The `pairing-ended` event: the device was allowed (from anywhere), turned away, or its code ran out.
struct PairingEnded: Decodable, Sendable {
    let code: String
}

/// One thing the server's event stream says to this device.
public enum DeviceEvent: Sendable, Hashable {
    /// Something to do here: play, pause, …
    case command(DeviceCommand)
    /// A device asking to connect (signed in as the main profile only). Sent as it starts waiting, and for every
    /// device already waiting when the stream opens.
    case pairing(PairingRequest)
    /// That device has stopped waiting: whatever asked about it can go.
    case pairingEnded(code: String)
    /// What a device is playing changed (nil: it stopped), or it opened or closed Flexarr (`online`, when the server
    /// says). Only on a stream opened with `nowPlaying` (servers from 0.56).
    case nowPlaying(deviceId: String, NowPlaying?, online: Bool?)
}

/// What `/me` says about this client.
public struct SignInInfo: Decodable, Sendable, Equatable {
    public let profileId: String
    /// "api-key" (the server's key itself), "device" (this device's own token), "tailscale" or "local".
    public let method: String
    public let isAdmin: Bool
    /// The main profile is chosen here, but managing the server (allowing a device in, say) takes its PIN first
    /// (`unlockAdmin`). Absent from servers before 0.56, where choosing it was enough.
    public var canUnlock: Bool? = nil
    /// The main profile has no PIN yet, so there's nothing to unlock with: it's set in a browser. Absent from servers
    /// before 0.56.
    public var adminPinMissing: Bool? = nil
    /// When managing the server takes the PIN again; nil when locked (or for the API key, which always may). Absent
    /// from servers before 0.56.
    public var unlockedUntil: Date? = nil
    /// The profile is a child's: the kids app. Absent from servers before 0.56.
    public var isKids: Bool? = nil
    /// The profile's age limit on the UK's steps (0 is U, 8 PG, then 12, 15, 18); nil, none. Absent from servers
    /// before 0.56.
    public var maxRatingAge: Int? = nil
    /// This device is locked to kids profiles: only they're offered until the admin PIN releases it.
    /// Absent from servers before 0.56.
    public var kidsLock: Bool? = nil
    /// A family guest's device: it stays on its profile and has none of the household's devices. Absent from
    /// servers before 0.57.
    public var isGuest: Bool? = nil
    /// The profile's chosen language (a BCP 47 code); nil follows the device. Absent from servers before 0.61.
    public var language: String? = nil
    /// Nobody has chosen who's watching on this device, and being the main profile takes its own PIN: show "Who's
    /// watching?". Until a profile is chosen, the server refuses anything else (`FlexarrClient.onChooseProfile`).
    /// Absent from servers before 0.63.
    public var chooseProfile: Bool? = nil
    /// The server's address on its home network (`http://192.168.1.50:8383`), for a household device away from home:
    /// the app uses it instead of the tunnel while it answers (and says it's the same server). Nil for a guest, a server
    /// in Docker, or when the server can't tell. Absent from servers before 0.67. Read as text, so a value the app can't
    /// use never spoils the rest of the answer: `homeAddress` is what's used.
    public var homeUrl: String? = nil

    /// `homeUrl` when it's one a household device may use (see `FlexarrClient.householdHome`).
    public var homeAddress: URL? { FlexarrClient.householdHome(homeUrl) }
}

/// What `POST /admin/unlock` answers.
struct AdminUnlock: Decodable, Sendable {
    let unlockedUntil: Date?
}

struct DeviceToken: Decodable, Sendable {
    let token: String
}

// MARK: - Profiles

/// A person in the household: their own watch history, Continue Watching and (optionally) a PIN.
public struct Profile: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let name: String
    /// "#a9c2ec"; the circle behind the initial when there's no picture.
    public let color: String
    public let hasPin: Bool
    public let isMain: Bool
    /// The profile the request that fetched this list acted for.
    public let isCurrent: Bool
    public let hiddenLibraryIds: [String]
    /// The picture's server-relative URL, or nil to show the initial on the colour.
    public let image: String?
    /// The order of the libraries in every app's menu: library ids, and "live-tv" for Live TV's place. Empty, by
    /// name. Absent from servers before 0.54, which keep no order: the Apple TV then keeps its own.
    public var libraryOrder: [String]? = nil
    /// Choosing it here asks for its PIN (the main profile doesn't, on a device its owner signed in). Absent from
    /// servers before 0.56: see `needsPinToChoose`.
    public var asksPin: Bool? = nil
    /// Its age limit on the UK's steps (0 is U, 8 PG, then 12, 15, 18); nil, none. Absent from servers before 0.56.
    public var maxRatingAge: Int? = nil
    /// A child's profile: the kids app, and leaving it takes the admin PIN. Absent from servers before 0.56.
    public var isKids: Bool? = nil
    /// The PIN choosing it here asks for is the admin PIN, not its own. Absent from servers before 0.57: see
    /// `asksAdminPinToChoose`.
    public var asksAdminPin: Bool? = nil
    /// The menu items this profile leaves out (`NavigationItem`'s raw values; any this app doesn't know mean nothing),
    /// chosen in Settings on the web. Only off the menu: still reachable from Home's rows, links and Siri. Absent from
    /// servers before 0.58: nothing hidden.
    public var hiddenNavigation: [String]? = nil

    public init(id: String, name: String, color: String, hasPin: Bool = false, isMain: Bool = false,
                isCurrent: Bool = false, hiddenLibraryIds: [String] = [], image: String? = nil, libraryOrder: [String]? = nil,
                asksPin: Bool? = nil, maxRatingAge: Int? = nil, isKids: Bool? = nil, asksAdminPin: Bool? = nil,
                hiddenNavigation: [String]? = nil) {
        self.id = id
        self.name = name
        self.color = color
        self.hasPin = hasPin
        self.isMain = isMain
        self.isCurrent = isCurrent
        self.hiddenLibraryIds = hiddenLibraryIds
        self.image = image
        self.libraryOrder = libraryOrder
        self.asksPin = asksPin
        self.maxRatingAge = maxRatingAge
        self.isKids = isKids
        self.asksAdminPin = asksAdminPin
        self.hiddenNavigation = hiddenNavigation
    }

    /// The profile leaves this out of the menu.
    public func hidesFromMenu(_ item: NavigationItem) -> Bool {
        hiddenNavigation?.contains(item.rawValue) == true
    }

    /// A child's profile (servers before 0.56 have none).
    public var isKidsProfile: Bool { isKids == true }

    /// Has an age limit: Discover, Coming Soon and requests aren't for it, since their titles have no age to check.
    public var hasAgeLimit: Bool { maxRatingAge != nil }

    /// Choosing it here asks for its PIN: as the server says, or on older servers whenever it has one.
    public var needsPinToChoose: Bool { asksPin ?? hasPin }

    /// The PIN choosing it here asks for is the admin PIN: as the server says, or on older servers for a main profile
    /// with no PIN of its own (the only one there it could be).
    public var asksAdminPinToChoose: Bool { asksAdminPin ?? (isMain && !hasPin) }

    /// The first letter, shown when there's no picture.
    public var initial: String {
        name.trimmingCharacters(in: .whitespaces).first.map { String($0).uppercased() } ?? "?"
    }
}

/// A menu item a profile can hide (`Profile.hiddenNavigation`). Not every app has every one in its menu.
public enum NavigationItem: String, Sendable, CaseIterable {
    case watchlist
    case collections
    case playlists
    case liveTv = "live-tv"
    case discover
    case upcoming
}

public enum LibraryOrder {
    /// Live TV's place in a profile's library order.
    public static let liveTv = "live-tv"

    /// The profile's order after the `shown` entries were put in a new order. Entries this app doesn't show (Live TV
    /// on iPhone, a library hidden from it) keep the places they had; the shown ones fill the rest in their new order,
    /// and any the saved order didn't have yet follow.
    public static func reordered(saved: [String], shown: [String]) -> [String] {
        let showing = Set(shown)
        var next = shown[...]
        let order = saved.compactMap { showing.contains($0) ? next.popFirst() : $0 }
        return order + next
    }

    /// `entries` in the order of `saved`; any it doesn't mention, such as a new library, after them as they came.
    public static func sorted<T>(_ entries: [T], by saved: [String], id: (T) -> String) -> [T] {
        let rank = Dictionary(saved.enumerated().map { ($1.lowercased(), $0) }, uniquingKeysWith: { first, _ in first })
        return entries.enumerated()
            .sorted { (rank[id($0.element).lowercased()] ?? saved.count + $0.offset) < (rank[id($1.element).lowercased()] ?? saved.count + $1.offset) }
            .map(\.element)
    }
}

/// What choosing a profile returns: the token to send as `X-Flexarr-Profile` from then on.
public struct ProfileSelection: Decodable, Sendable, Equatable {
    public let token: String
    public let profile: Profile
}

struct SelectProfileRequest: Codable, Sendable {
    let pin: String?
    /// Leaving a kids profile: the admin PIN.
    var parentPin: String? = nil
}

struct KidsLockRequest: Codable, Sendable {
    let pin: String?
    var profileId: String? = nil
}

// MARK: - Downloads

public enum DownloadQuality: String, ForwardCompatibleEnum, Identifiable {
    case original = "Original", high = "High", medium = "Medium", small = "Small"
    /// A quality from a newer server: listed, but never asked for.
    case unknown

    public var id: String { rawValue }

    /// "Original", "High (1080p)".
    public var label: String {
        switch self {
        case .original: t(Words.originalQuality)
        case .high: t("High (1080p)")
        case .medium: t("Medium (720p)")
        case .small: t("Small (480p)")
        case .unknown: t("Other")
        }
    }
}

public enum DownloadStatus: String, ForwardCompatibleEnum {
    case queued = "Queued", preparing = "Preparing", ready = "Ready", received = "Received", failed = "Failed", expired = "Expired"
    /// Deleted from the phone: a podcast episode the server won't offer for auto-download again.
    case removed = "Removed"
    case unknown
}

/// A size a title can be downloaded at, about how big it'll be, and whether it can be (an Original the phone
/// can't play can't).
public struct DownloadOption: Codable, Sendable, Hashable, Identifiable {
    public let quality: DownloadQuality
    public let estimatedBytes: Int64
    public let available: Bool

    public var id: DownloadQuality { quality }
}

/// A download on the server: being got ready, ready to fetch, or fetched; with what's needed to show and play the
/// title offline.
public struct OfflineDownload: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let itemId: String
    public let quality: DownloadQuality
    public let status: DownloadStatus
    public let progress: Double
    public let sizeBytes: Int64?
    public let error: String?
    public let item: ItemSummary
    public let markers: [Marker]
    public let durationSeconds: Double
    public let nextId: String?
    /// What the file comes as once it's ready: "….mp4", or a track's "….mp3", "….flac" or "….m4a". Absent from
    /// servers before music downloads, which only sent MP4s.
    public var fileName: String? = nil

    /// The extension the file should be kept under, so the device's player opens it: "mp4" unless the server says.
    public var fileExtension: String {
        let ext = (fileName as NSString?)?.pathExtension ?? ""
        return ext.isEmpty ? "mp4" : ext
    }
}

struct DownloadRequestBody: Codable, Sendable {
    let itemId: String
    let quality: DownloadQuality
}

struct OfflineProgressBody: Codable, Sendable {
    let positionSeconds: Double
    let finished: Bool
    /// ISO 8601, as the server reads it.
    let playedAt: String
}

extension PlaybackInfo {
    /// A downloaded file played with no server session: its own markers for Skip Intro, and the next episode if
    /// that's downloaded too.
    public static func offline(file: URL, item: ItemSummary, markers: [Marker], durationSeconds: Double, startPositionSeconds: Double,
                               next: ItemSummary?, preferences: PlaybackPreferences?) -> PlaybackInfo {
        PlaybackInfo(sessionId: "offline-\(item.id)", method: .directPlay, url: file.absoluteString, reasons: [], durationSeconds: durationSeconds,
                     startPositionSeconds: startPositionSeconds, fileId: item.id, audioTracks: [], selectedAudioIndex: nil, subtitles: [],
                     selectedSubtitleKey: nil, subtitleBurnedIn: false, markers: markers, item: item, ancestors: [], next: next,
                     transcodeSummary: nil, shuffle: nil, preferences: preferences)
    }

    /// Played from a downloaded file rather than streamed.
    public var isOffline: Bool { sessionId.hasPrefix("offline-") }
}

// MARK: - Devices

/// The button a player is offering over the picture.
public enum PlayerPrompt: String, ForwardCompatibleEnum {
    case skipIntro = "SkipIntro", skipRecap = "SkipRecap", nextEpisode = "NextEpisode", unknown
}

/// A soundtrack or subtitle track in a player, as it names it.
public struct PlayerTrack: Codable, Sendable, Hashable, Identifiable {
    /// The player's own id for it, to choose it from a remote.
    public let id: String
    public let label: String
    public let selected: Bool

    public init(id: String, label: String, selected: Bool) {
        self.id = id
        self.label = label
        self.selected = selected
    }
}

/// The tracks a player can switch between. No subtitle selected: they're off.
public struct PlayerTracks: Codable, Sendable, Hashable {
    public let audio: [PlayerTrack]
    public let subtitles: [PlayerTrack]

    public init(audio: [PlayerTrack], subtitles: [PlayerTrack]) {
        self.audio = audio
        self.subtitles = subtitles
    }
}

/// What a device last reported playing.
public struct NowPlaying: Codable, Sendable, Hashable {
    public let item: ItemSummary
    public let positionSeconds: Double
    public let durationSeconds: Double
    public let paused: Bool
    /// When the device said where it was: playing, it's further on by now. Absent from servers before 0.56.
    public var reportedAt: Date? = nil
    /// The rest are absent from servers before 0.56, and from devices whose app doesn't tell remotes.
    public var rate: Double? = nil
    /// The button over the picture; absent, none.
    public var prompt: PlayerPrompt? = nil
    public var hasNext: Bool? = nil
    public var tracks: PlayerTracks? = nil
    public var sound: DeviceSound? = nil
    /// Whose it is: the profile it plays against. Absent from servers before 0.56 (the device's own profile stands in).
    public var profileId: String? = nil
    /// The chapter of a book playing. Absent from servers before 0.58.
    public var chapter: String? = nil

    enum CodingKeys: String, CodingKey {
        case item, positionSeconds, durationSeconds, paused, reportedAt, rate, prompt, hasNext, tracks, sound, profileId, chapter
        /// How long ago the report was by the server's clock (servers from 0.56): `reportedAt` is worked out from it on
        /// this device's clock, so a server whose clock is off doesn't throw the times out.
        case ageSeconds
    }

    /// The details a remote shows are read leniently: one a newer (or misbehaving) player sent that this app can't read
    /// is left out, rather than failing the whole device list.
    public init(from decoder: Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        item = try c.decode(ItemSummary.self, forKey: .item)
        positionSeconds = try c.decode(Double.self, forKey: .positionSeconds)
        durationSeconds = try c.decode(Double.self, forKey: .durationSeconds)
        paused = try c.decode(Bool.self, forKey: .paused)
        if let age = (try? c.decodeIfPresent(Double.self, forKey: .ageSeconds)) ?? nil {
            reportedAt = Date().addingTimeInterval(-max(0, age))
        } else {
            reportedAt = (try? c.decodeIfPresent(Date.self, forKey: .reportedAt)) ?? nil
        }
        rate = (try? c.decodeIfPresent(Double.self, forKey: .rate)) ?? nil
        prompt = (try? c.decodeIfPresent(PlayerPrompt.self, forKey: .prompt)) ?? nil
        hasNext = (try? c.decodeIfPresent(Bool.self, forKey: .hasNext)) ?? nil
        tracks = (try? c.decodeIfPresent(PlayerTracks.self, forKey: .tracks)) ?? nil
        sound = (try? c.decodeIfPresent(DeviceSound.self, forKey: .sound)) ?? nil
        profileId = (try? c.decodeIfPresent(String.self, forKey: .profileId)) ?? nil
        chapter = (try? c.decodeIfPresent(String.self, forKey: .chapter)) ?? nil
    }

    public func encode(to encoder: Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(item, forKey: .item)
        try c.encode(positionSeconds, forKey: .positionSeconds)
        try c.encode(durationSeconds, forKey: .durationSeconds)
        try c.encode(paused, forKey: .paused)
        try c.encodeIfPresent(reportedAt, forKey: .reportedAt)
        try c.encodeIfPresent(rate, forKey: .rate)
        try c.encodeIfPresent(prompt, forKey: .prompt)
        try c.encodeIfPresent(hasNext, forKey: .hasNext)
        try c.encodeIfPresent(tracks, forKey: .tracks)
        try c.encodeIfPresent(sound, forKey: .sound)
        try c.encodeIfPresent(profileId, forKey: .profileId)
        try c.encodeIfPresent(chapter, forKey: .chapter)
    }

    public init(item: ItemSummary, positionSeconds: Double, durationSeconds: Double, paused: Bool, reportedAt: Date? = nil, rate: Double? = nil,
                prompt: PlayerPrompt? = nil, hasNext: Bool? = nil, tracks: PlayerTracks? = nil, sound: DeviceSound? = nil, profileId: String? = nil) {
        self.profileId = profileId
        self.item = item
        self.positionSeconds = positionSeconds
        self.durationSeconds = durationSeconds
        self.paused = paused
        self.reportedAt = reportedAt
        self.rate = rate
        self.prompt = prompt
        self.hasNext = hasNext
        self.tracks = tracks
        self.sound = sound
    }

    /// Where it has got to by `date`: the reported position, moved on by the time since while playing.
    public func position(at date: Date) -> Double {
        guard !paused, let reportedAt else { return positionSeconds }
        let moved = positionSeconds + max(0, date.timeIntervalSince(reportedAt)) * (rate ?? 1)
        return durationSeconds > 0 ? min(moved, durationSeconds) : moved
    }
}

/// An Apple TV, iPhone or iPad signed in to the server, as a place to play something.
public struct Device: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let name: String
    /// Flexarr is open on it and would take a command now. Offline, a command waits two minutes for it.
    public var online: Bool
    public let lastUsedAt: Date
    public let profileId: String
    public let profileName: String?
    /// The device asking.
    public let isThisOne: Bool
    public var nowPlaying: NowPlaying?
    /// What it is. Absent from servers before 0.54, and until its app says.
    public var deviceType: DeviceType? = nil
    /// The commands it takes, for a remote to offer only those. Absent from servers before 0.56 and from apps that don't
    /// say: then only play, pause, resume, stop and watch.
    public var accepts: [DeviceCommandKind]? = nil

    /// It would take `kind`.
    public func takes(_ kind: DeviceCommandKind) -> Bool {
        accepts?.contains(kind) ?? [.play, .pause, .resume, .stop, .watch].contains(kind)
    }

    /// A TV, as far as a remote is concerned: an Apple TV or Android TV, or (from servers before 0.54, which don't say
    /// what devices are) anything.
    public var isTV: Bool {
        guard let deviceType else { return true }
        return deviceType == .appleTv || deviceType == .androidTv
    }

    public init(id: String, name: String, online: Bool, lastUsedAt: Date, profileId: String, profileName: String?, isThisOne: Bool, nowPlaying: NowPlaying?,
                deviceType: DeviceType? = nil, accepts: [DeviceCommandKind]? = nil) {
        self.id = id
        self.name = name
        self.online = online
        self.lastUsedAt = lastUsedAt
        self.profileId = profileId
        self.profileName = profileName
        self.isThisOne = isThisOne
        self.nowPlaying = nowPlaying
        self.deviceType = deviceType
        self.accepts = accepts
    }
}

public enum DeviceCommandKind: String, ForwardCompatibleEnum {
    case play = "Play", pause = "Pause", resume = "Resume", stop = "Stop", watch = "Watch", sound = "Sound"
    /// From a remote (servers from 0.56): go to `seconds`, jump by `seconds`, the next or previous episode, skip the
    /// intro or recap, change soundtrack or subtitles (`trackId`), change speed (`rate`).
    case seek = "Seek", skip = "Skip", next = "Next", previous = "Previous", skipSegment = "SkipSegment"
    case audioTrack = "AudioTrack", subtitleTrack = "SubtitleTrack", rate = "Rate"
    /// The sleep timer: stop after `seconds`, or at the end of the book's chapter (`endOfChapter`); neither turns it
    /// off. Sent only to devices that list it in `accepts`. Absent from servers before 0.58.
    case sleep = "Sleep"
    /// Not a command: listed in `accepts`, it says this device plays audiobooks, so remotes offer books to it.
    /// Absent from servers before 0.58.
    case book = "Book"
    case unknown
}

/// Sound settings for this device to take, from another device or an assistant. Each one that's absent stays as it is;
/// values are "Off"/"Low"/"Medium"/"High", "Off"/"On"/"Scheduled" and "Auto"/"Stereo"/"Surround".
public struct DeviceSound: Codable, Sendable, Hashable {
    public let dialogueBoost: String?
    public let nightMode: String?
    public let speakers: String?

    public init(dialogueBoost: String? = nil, nightMode: String? = nil, speakers: String? = nil) {
        self.dialogueBoost = dialogueBoost
        self.nightMode = nightMode
        self.speakers = speakers
    }
}

/// Something another device, the web app or an assistant asked this device to do.
public struct DeviceCommand: Codable, Sendable, Hashable, Identifiable {
    public let id: String
    public let kind: DeviceCommandKind
    /// With `play`, the film, episode or track to start (never a show: the server has worked out the episode).
    public let itemId: String?
    public let fromBeginning: Bool
    /// Who asked ("Dan's iPhone"), when known.
    public let sentBy: String?
    public let sentAt: Date
    /// With `play` and a show as the item: its episodes in a random order.
    public let shuffle: Bool
    /// With `watch`, the Live TV channel to put on.
    public let channelId: String?
    /// With `play`, the profile to play it as: switch to it first (asking for its PIN, if it has one). Absent from
    /// servers before 0.54, and when it's whoever is watching here.
    public let profileId: String?
    /// With `sound`, the settings to change. Absent from servers before 0.56.
    public var sound: DeviceSound? = nil
    /// With `seek`, where to go; with `skip`, how far (negative: back).
    public var seconds: Double? = nil
    /// With `audioTrack` or `subtitleTrack`, the player's id for the track (absent with `subtitleTrack`: off).
    public var trackId: String? = nil
    /// With `rate`, the speed.
    public var rate: Double? = nil
    /// With `stop`: it's carrying on on `sentBy` (Continue on iPhone), so the TV says so. Absent from servers before 0.56.
    public var handOff: Bool? = nil
    /// With `sleep`: stop at the end of the book's chapter. Absent from servers before 0.58.
    public var endOfChapter: Bool? = nil

    public init(id: String, kind: DeviceCommandKind, itemId: String?, fromBeginning: Bool, sentBy: String?, sentAt: Date, shuffle: Bool = false,
                channelId: String? = nil, profileId: String? = nil, sound: DeviceSound? = nil, seconds: Double? = nil, trackId: String? = nil,
                rate: Double? = nil) {
        self.id = id
        self.kind = kind
        self.itemId = itemId
        self.fromBeginning = fromBeginning
        self.sentBy = sentBy
        self.sentAt = sentAt
        self.shuffle = shuffle
        self.channelId = channelId
        self.profileId = profileId
        self.sound = sound
        self.seconds = seconds
        self.trackId = trackId
        self.rate = rate
    }

    public init(from decoder: Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        id = try container.decode(String.self, forKey: .id)
        kind = try container.decode(DeviceCommandKind.self, forKey: .kind)
        itemId = try container.decodeIfPresent(String.self, forKey: .itemId)
        fromBeginning = try container.decodeIfPresent(Bool.self, forKey: .fromBeginning) ?? false
        sentBy = try container.decodeIfPresent(String.self, forKey: .sentBy)
        sentAt = try container.decode(Date.self, forKey: .sentAt)
        shuffle = try container.decodeIfPresent(Bool.self, forKey: .shuffle) ?? false // servers before 0.23 don't send it
        channelId = try container.decodeIfPresent(String.self, forKey: .channelId)
        profileId = try container.decodeIfPresent(String.self, forKey: .profileId)
        sound = try? container.decodeIfPresent(DeviceSound.self, forKey: .sound)
        seconds = try container.decodeIfPresent(Double.self, forKey: .seconds)
        trackId = try container.decodeIfPresent(String.self, forKey: .trackId)
        rate = try container.decodeIfPresent(Double.self, forKey: .rate)
        handOff = try? container.decodeIfPresent(Bool.self, forKey: .handOff)
        endOfChapter = try? container.decodeIfPresent(Bool.self, forKey: .endOfChapter)
    }
}

/// What came of telling a device to do something.
public struct DeviceCommandResult: Codable, Sendable, Hashable {
    /// The device took it. False: Flexarr isn't open on it; the command waits two minutes for it to be opened.
    public let delivered: Bool
    public let deviceName: String
    /// For play: what will play (the episode, when a show was asked for).
    public let item: ItemSummary?
    /// For watch: the channel being put on.
    public let channel: String?
}

/// Pause, resume or stop, for `FlexarrClient.control(device:_:)`; from servers from 0.56, to a device that takes
/// them (`Device.takes`), next, previous and skipping the intro.
public enum DeviceControl: String, Sendable {
    case pause, resume, stop
    case next, previous, skipSegment = "skip-segment"

    /// The command it sends.
    public var kind: DeviceCommandKind {
        switch self {
        case .pause: .pause
        case .resume: .resume
        case .stop: .stop
        case .next: .next
        case .previous: .previous
        case .skipSegment: .skipSegment
        }
    }
}

struct DeviceSeekBody: Codable, Sendable {
    let positionSeconds: Double
}

struct DeviceSkipBody: Codable, Sendable {
    let seconds: Double
}

struct DeviceTrackBody: Codable, Sendable {
    let trackId: String?
}

struct DeviceRateBody: Codable, Sendable {
    let rate: Double
}

struct LiveActivityBody: Codable, Sendable {
    let token: String
    let environment: String
    let itemId: String
}

/// The `now-playing` event.
struct DeviceNowPlayingEvent: Decodable, Sendable {
    let deviceId: String
    let nowPlaying: NowPlaying?
    /// Absent from servers before 0.56's later builds.
    var online: Bool? = nil
}

struct DeviceWatchBody: Codable, Sendable {
    let channelId: String
}

struct DevicePlayBody: Codable, Sendable {
    let itemId: String
    let fromBeginning: Bool
    let shuffle: Bool
    /// Left out when nil: servers before 0.54 don't know it.
    var profileId: String?
    /// Left out when nil.
    var startSeconds: Double?
}

// MARK: - Subtitles

/// Where subtitles sit: at the foot of the picture, raised a little or a lot, or at the top.
public enum SubtitlePosition: String, ForwardCompatibleEnum, CaseIterable {
    case bottom = "Bottom", raised = "Raised", higher = "Higher", top = "Top", unknown

    public static var allCases: [SubtitlePosition] { [.bottom, .raised, .higher, .top] }

    public var label: String {
        switch self {
        case .bottom, .unknown: t("Bottom")
        case .raised: t("Raised")
        case .higher: t("Higher")
        case .top: t("Top")
        }
    }

    /// How far above the picture's foot the bottom of a subtitle sits, as a share of the picture's height (as the web
    /// player places them); nil at the top.
    public var lift: Double? {
        switch self {
        case .bottom, .unknown: 0.08
        case .raised: 0.16
        case .higher: 0.26
        case .top: nil
        }
    }
}

/// Where a profile wants subtitles: its position, and whether wide films put them in the black bar below the picture.
public struct SubtitlePlacement: Sendable, Hashable {
    public var position: SubtitlePosition
    public var inBlackBars: Bool

    public init(position: SubtitlePosition = .bottom, inBlackBars: Bool = false) {
        self.position = position
        self.inBlackBars = inBlackBars
    }
}

/// How big subtitles are drawn: one setting per profile, followed by every device.
public enum SubtitleSize: String, ForwardCompatibleEnum, CaseIterable {
    case small = "Small", standard = "Standard", large = "Large", extraLarge = "ExtraLarge", unknown

    public static var allCases: [SubtitleSize] { [.small, .standard, .large, .extraLarge] }

    public var label: String {
        switch self {
        case .small: t("Small")
        case .standard, .unknown: t("Standard")
        case .large: t("Large")
        case .extraLarge: t("Extra large")
        }
    }

    /// Percent of the player's own size (as the web player scales its cues).
    public var percent: Int {
        switch self {
        case .small: 80
        case .standard, .unknown: 100
        case .large: 125
        case .extraLarge: 150
        }
    }
}

struct SubtitleDelayBody: Codable, Sendable {
    let seconds: Double
}

struct AudioDelayBody: Codable, Sendable {
    let seconds: Double
}

struct PlaybackSpeedBody: Codable, Sendable {
    let speed: Double
}

extension HomeRow {
    /// The sort to open a music library's Albums with, when the row's link leads there (`?view=albums`, as
    /// *New albums* does). Nil for every other link.
    public var albumsSort: LibrarySort? {
        guard let link, let components = URLComponents(string: link), components.path.hasPrefix("/library/") else { return nil }
        let query = components.queryItems ?? []
        guard query.contains(where: { $0.name == "view" && $0.value == "albums" }) else { return nil }
        return query.first(where: { $0.name == "sort" })?.value.flatMap(LibrarySort.init(rawValue:)) ?? .title
    }
}
