package io.github.flexarr.core

import io.github.flexarr.core.i18n.Words
import io.github.flexarr.core.i18n.t
import io.github.flexarr.core.i18n.tk
import kotlinx.serialization.EncodeDefault
import kotlinx.serialization.ExperimentalSerializationApi
import kotlinx.serialization.KSerializer
import kotlinx.serialization.Serializable
import kotlinx.serialization.descriptors.PrimitiveKind
import kotlinx.serialization.descriptors.PrimitiveSerialDescriptor
import kotlinx.serialization.encoding.Decoder
import kotlinx.serialization.encoding.Encoder
import kotlin.math.abs
import kotlin.math.max

// Kotlin mirrors of `frontend/src/api/types.ts`, as FlexarrKit's Models.swift is for the Apple apps. JSON is camelCase,
// enums are strings and timestamps ISO 8601 (kept as strings until something needs them as times). Only what the app
// uses is here: the decoder ignores the rest. A field newer than the oldest server the app supports is nullable with
// a default, noted "Absent from servers before …".

// Enums

/** A string enum that decodes values from a newer server as its `Unknown` instead of failing. */
interface ForwardCompatibleEnum {
    val raw: String
}

open class ForwardCompatibleEnumSerializer<T>(
    name: String,
    private val values: List<T>,
    private val unknown: T,
) : KSerializer<T> where T : Enum<T>, T : ForwardCompatibleEnum {
    override val descriptor = PrimitiveSerialDescriptor("io.github.flexarr.$name", PrimitiveKind.STRING)
    override fun deserialize(decoder: Decoder): T = decoder.decodeString().let { raw -> values.firstOrNull { it.raw == raw } ?: unknown }
    override fun serialize(encoder: Encoder, value: T) = encoder.encodeString(value.raw)
}

@Serializable(with = LibraryType.Serializer::class)
enum class LibraryType(override val raw: String) : ForwardCompatibleEnum {
    Movies("Movies"), TvShows("TvShows"), Music("Music"), Podcasts("Podcasts"), HomeVideos("HomeVideos"),
    /** Absent from servers before 0.58. Kids profiles never see these. */
    Audiobooks("Audiobooks"),
    Unknown("");

    object Serializer : ForwardCompatibleEnumSerializer<LibraryType>("LibraryType", entries, Unknown)
}

@Serializable(with = MediaKind.Serializer::class)
enum class MediaKind(override val raw: String) : ForwardCompatibleEnum {
    Movie("Movie"), Series("Series"), Season("Season"), Episode("Episode"),
    Artist("Artist"), Album("Album"), Track("Track"),
    Podcast("Podcast"), PodcastEpisode("PodcastEpisode"),
    /** A book: its files play as one timeline. Absent from servers before 0.58. */
    Audiobook("Audiobook"),
    Unknown("");

    /** Something that plays: a film, an episode or a track (the rest open to their contents). */
    val isPlayable: Boolean get() = this == Movie || this == Episode || this == Track || this == PodcastEpisode

    /** An artist, album or track: listened to, not watched, so the music screens and player take it. */
    val isMusic: Boolean get() = this == Artist || this == Album || this == Track

    object Serializer : ForwardCompatibleEnumSerializer<MediaKind>("MediaKind", entries, Unknown)
}

@Serializable(with = PlaybackMethod.Serializer::class)
enum class PlaybackMethod(override val raw: String) : ForwardCompatibleEnum {
    DirectPlay("DirectPlay"), Transcode("Transcode"), Unknown("");

    object Serializer : ForwardCompatibleEnumSerializer<PlaybackMethod>("PlaybackMethod", entries, Unknown)
}

@Serializable(with = MarkerType.Serializer::class)
enum class MarkerType(override val raw: String) : ForwardCompatibleEnum {
    Intro("Intro"), Recap("Recap"), Credits("Credits"), Unknown("");

    object Serializer : ForwardCompatibleEnumSerializer<MarkerType>("MarkerType", entries, Unknown)
}

@Serializable(with = HomeRowStyle.Serializer::class)
enum class HomeRowStyle(override val raw: String) : ForwardCompatibleEnum {
    Poster("poster"), Wide("wide"), Top10("top10"),
    /** The items are tracks (most played, say): shown as tracks that play, not titles that open. */
    Tracks("tracks"),
    /** The profile's playlists; `items` is empty. */
    Playlists("playlists"),
    /** Favourite TV channels; `items` is empty. */
    Live("live"),
    /** Where the app's own New podcasts row goes ([HOME_PODCASTS_ROW_ID]); `items` is empty. Absent from servers before 0.58. */
    Podcasts("podcasts"),
    /** The profile's daily music mixes ("Made for you", [MUSIC_MIXES_ROW_ID]); `items` is empty, the mixes are in `mixes`. */
    Mixes("mixes"),
    /** Coming soon; `items` is empty, what's coming is in [Home.upcoming]. */
    Upcoming("upcoming"),
    Unknown("");

    object Serializer : ForwardCompatibleEnumSerializer<HomeRowStyle>("HomeRowStyle", entries, Unknown)
}

// System

@Serializable
data class SystemStatus(
    val appName: String,
    val version: String,
    val osDescription: String = "",
    val startTime: String? = null,
    /** The server's address for away from home (over Tailscale), once remote access is turned on. */
    val remoteUrl: String? = null,
    /** Whether the server's owner has turned on error reports (to Sentry) for the apps. Absent from older servers: off. */
    val errorReports: ErrorReportSetting? = null,
    /**
     * The server's own random id, which [FlexarrClient.serverIdAt] asks another address for before the app sends its
     * sign-in there. Absent from servers before 0.55.
     */
    val serverId: String? = null,
    /** What the server is called: the name its admin gave it, or its machine's name. Absent from servers before 0.61. */
    val serverName: String? = null,
    /**
     * Whether an admin chose [serverName] (rather than it being the machine's name): a family guest is shown "Dan's
     * Flexarr" until then. Absent from servers before 0.61.
     */
    val serverNamed: Boolean? = null,
    /**
     * True when [remoteUrl] is absent because remote access is off; false when it's absent because Tailscale on the
     * server couldn't say just now (starting after a restart, say): the address kept from before stays. Absent from
     * servers before 0.67.1, whose missing [remoteUrl] is taken the same way.
     */
    val remoteAccessOff: Boolean? = null,
) {
    /** The name to show on this sign-in: a guest only sees one an admin chose. */
    fun serverName(forGuest: Boolean): String? = if (forGuest && serverNamed == false) null else serverName
}

/** The server's error-report switch, which the apps follow: off unless the owner turned it on. */
@Serializable
data class ErrorReportSetting(
    val enabled: Boolean,
    /** A random id for the server, not tied to anything else: the only "user" an error report carries. */
    val installId: String? = null,
)

// Libraries

@Serializable
data class Library(
    val id: String,
    val name: String,
    val type: LibraryType,
    val folders: List<String> = emptyList(),
    val itemCount: Int,
    /** A scan under way. */
    val scan: ScanStatus? = null,
)

@Serializable
data class ScanStatus(val path: String, val total: Int, val processed: Int)

@Serializable
data class Paged<T>(
    val total: Int,
    val items: List<T>,
)

/** Sort orders accepted by `GET /libraries/{id}/items`; `raw` is the query value (none for title). */
enum class LibrarySort(val raw: String, private val english: String) {
    Title("", tk(Words.sortAToZ)),
    Added("added", tk(Words.recentlyAdded)),
    Year("year", tk(Words.year)),
    Rating("rating", tk(Words.rating)),
    ;

    val label: String get() = t(english)
}

// Items

@Serializable
data class Artwork(
    val poster: String? = null,
    val backdrop: String? = null,
    val logo: String? = null,
    val thumb: String? = null,
)

@Serializable
data class UserData(
    val positionSeconds: Double,
    val watched: Boolean,
    val playCount: Int,
    val unwatchedCount: Int? = null,
    /** When it was last played (ISO 8601, UTC); null if never. */
    val lastPlayedAt: String? = null,
)

@Serializable
data class ItemSummary(
    val id: String,
    val libraryId: String,
    val parentId: String? = null,
    val kind: MediaKind,
    val title: String,
    val year: Int? = null,
    val seasonNumber: Int? = null,
    val episodeNumber: Int? = null,
    val episodeNumberEnd: Int? = null,
    val airDate: String? = null,
    val childCount: Int,
    val durationSeconds: Double? = null,
    val resolution: String? = null,
    val artwork: Artwork,
    val accentColor: String? = null,
    val communityRating: Double? = null,
    /** Rotten Tomatoes critics, percent: the number behind [rottenTomatoes], and all servers before 0.59 send. */
    val criticRating: Double? = null,
    val contentRating: String? = null,
    val runtimeMinutes: Int? = null,
    val releaseDate: String? = null,
    val userData: UserData,
    /** The show for episodes and seasons; the artist for tracks and albums. */
    val seriesTitle: String? = null,
    /** The show's id for episodes and seasons. Absent from servers before it existed. */
    val seriesId: String? = null,
    /** In a home video library, everything is known by name rather than number. Absent from servers before home videos. */
    val homeVideo: Boolean? = null,
    /** When it came into the library (ISO 8601, no zone). */
    val addedAt: String? = null,
    /** A track's disc and its place on it. */
    val discNumber: Int? = null,
    val trackNumber: Int? = null,
    /** Tracks only: the track's own artist when it isn't the album's (a compilation's tracks, a featured artist). */
    val trackArtist: String? = null,
    /** A book's authors, narrator, series and length. Absent from servers before 0.58. */
    val book: BookSummary? = null,
    /** IMDb's rating out of 10, for movies and shows. Absent from servers before 0.59. */
    val imdbRating: Double? = null,
    /** The Rotten Tomatoes critics' score and its tomato. Absent from servers before 0.59 ([criticRating] has the number). */
    val rottenTomatoes: RottenTomatoes? = null,
)

/** Rotten Tomatoes' tomato for a critics' score. [Unknown] (a newer server's) is read from the score instead. */
@Serializable(with = RottenTomatoesState.Serializer::class)
enum class RottenTomatoesState(override val raw: String, private val english: String) : ForwardCompatibleEnum {
    Fresh("Fresh", tk("Fresh")), Rotten("Rotten", tk("Rotten")), CertifiedFresh("CertifiedFresh", tk("Certified Fresh")), Unknown("", "Rotten Tomatoes");

    /** Its tomato in words, in the language shown (Rotten Tomatoes' own name for [Unknown]). */
    val words: String get() = if (this == Unknown) english else t(english)

    object Serializer : ForwardCompatibleEnumSerializer<RottenTomatoesState>("RottenTomatoesState", entries, Unknown)
}

/** A Rotten Tomatoes critics' score, percent, and its tomato. */
@Serializable
data class RottenTomatoes(val score: Int, val state: RottenTomatoesState = RottenTomatoesState.Unknown)

@Serializable(with = VideoRange.Serializer::class)
enum class VideoRange(override val raw: String, val label: String) : ForwardCompatibleEnum {
    Sdr("Sdr", "SDR"), Hdr10("Hdr10", "HDR10"), Hlg("Hlg", "HLG"), DolbyVision("DolbyVision", "Dolby Vision"), Unknown("", "");

    object Serializer : ForwardCompatibleEnumSerializer<VideoRange>("VideoRange", entries, Unknown)
}

@Serializable
data class MediaFile(
    val id: String,
    val size: Long,
    val videoCodec: String? = null,
    val width: Int? = null,
    val height: Int? = null,
    val videoRange: VideoRange = VideoRange.Unknown,
    val audioCodec: String? = null,
    val audioChannels: Int? = null,
    /** HDR10+ scene-by-scene metadata on top of the HDR10. Absent from servers before 0.53. */
    val hdr10Plus: Boolean? = null,
) {
    /**
     * "4K", "1080p", "720p" or "SD": the class of the picture, by the server's own rule (VersionRules.ResolutionLabel),
     * so a wide film 1920×818 says 1080p as the line under its title does, not 818p.
     */
    val resolutionLabel: String?
        get() = resolutionClass(width, height)

    /** "HDR10+", "Dolby Vision, HDR10+"; null for SDR. */
    val pictureLabel: String?
        get() {
            if (videoRange == VideoRange.Sdr || videoRange == VideoRange.Unknown) return null
            if (hdr10Plus != true) return videoRange.label
            return if (videoRange == VideoRange.DolbyVision) "Dolby Vision, HDR10+" else "HDR10+"
        }
}

@Serializable(with = CreditRole.Serializer::class)
enum class CreditRole(override val raw: String) : ForwardCompatibleEnum {
    Actor("Actor"), Director("Director"), Writer("Writer"), Producer("Producer"), Creator("Creator"),
    /** A book's. Absent from servers before 0.58. */
    Author("Author"), Narrator("Narrator"), Translator("Translator"),
    Unknown("");

    object Serializer : ForwardCompatibleEnumSerializer<CreditRole>("CreditRole", entries, Unknown)
}

@Serializable
data class Credit(
    val personId: String,
    val name: String,
    val role: CreditRole,
    val character: String? = null,
    val image: String? = null,
)

@Serializable
data class GenreCount(
    val name: String,
    val count: Int,
    /** A backdrop from one of the library's titles in the genre, for its tile. Absent from servers before 0.54. */
    val backdrop: String? = null,
    /**
     * An audiobooks library's genre: up to three of its books' covers, newest first, for its tile. Absent from servers
     * before 0.58 and from films' and shows' genres.
     */
    val covers: List<String>? = null,
)

/** One of a title's versions: a file, in this copy of the title or another of its copies. */
@Serializable
data class TitleVersion(
    val fileId: String,
    /** "4K HDR", "1080p". */
    val label: String,
    /** "Director's Cut", from the file's name. */
    val edition: String? = null,
    val durationSeconds: Double? = null,
    val size: Long = 0,
    /** The profile's remembered choice. */
    val chosen: Boolean = false,
    /** What the file holds. */
    val videoCodec: String? = null,
    val audioCodec: String? = null,
    val audioChannels: Int? = null,
) {
    /** What it's called in the list: its label, then its cut and its length where those tell it from the others. */
    fun name(all: List<TitleVersion>): String {
        val lengths = all.mapNotNull { it.durationSeconds }.filter { it > 0 }
        // The server's rule for one cut (VersionRules): within 5% or a minute, whichever is more.
        val differ = lengths.any { a -> lengths.any { b -> abs(a - b) > max(60.0, 0.05 * max(a, b)) } }
        val parts = listOfNotNull(label, edition, if (differ) durationSeconds?.let(Format::runtime) else null).filter { it.isNotEmpty() }
        return if (parts.isEmpty()) "${size / 1_048_576} MB" else parts.joinToString(", ")
    }
}

/** Whether this is the same episode as [other], whichever linked copy each came from. */
fun ItemSummary.sameEpisode(other: ItemSummary): Boolean = id == other.id || (
    kind == MediaKind.Episode && other.kind == MediaKind.Episode && seasonNumber == other.seasonNumber &&
        (if (episodeNumber != null) episodeNumber == other.episodeNumber else airDate != null && airDate == other.airDate)
    )

@Serializable
data class ItemDetail(
    val item: ItemSummary,
    val overview: String? = null,
    val studio: String? = null,
    val genres: List<String> = emptyList(),
    val ancestors: List<ItemSummary> = emptyList(),
    val children: List<ItemSummary> = emptyList(),
    val credits: List<Credit> = emptyList(),
    val files: List<MediaFile> = emptyList(),
    /** Overviews of `children`, keyed by child id (seasons carry their episodes' overviews here). */
    val childOverviews: Map<String, String?> = emptyMap(),
    /**
     * Subtitles can be found for it through the server's Bazarr (a film or episode Sonarr or Radarr manage, with a
     * file), for `subtitleTargetId`. Absent from servers before 0.53.
     */
    val canSearchSubtitles: Boolean? = null,
    /** A film's or episode's versions to choose from, best first, with two or more. Absent from servers before 0.64. */
    val versions: List<TitleVersion>? = null,
    /** The copies of a linked title this profile can see, itself included. Absent from servers before 0.64. */
    val copyIds: List<String>? = null,
    /** Films and shows: whether it's on this profile's watchlist. Absent from servers before 0.56 (no watchlist). */
    val onWatchlist: Boolean? = null,
    /** A book's edition, series, chapters and bookmarks. Absent from servers before 0.58. */
    val book: BookDetail? = null,
    /** Films and shows: the trailer on YouTube, when the server knows one. Read through [trailerId]. */
    val trailerYouTubeId: String? = null,
    /** TMDB's id for a film or show, as text (a show's seasons are requested by it). */
    val tmdbId: String? = null,
) {
    /** The version the page describes: the one chosen, or else the best. */
    val shownVersion: TitleVersion? get() = versions?.firstOrNull { it.chosen } ?: versions?.firstOrNull()

    /** The file subtitles are found for: the version chosen, or else this copy's best file. */
    val subtitleTargetId: String? get() = versions?.firstOrNull { it.chosen }?.fileId ?: files.firstOrNull()?.id

    /** The trailer's YouTube id, only when it is one: anything else from metadata never reaches a player's address. */
    val trailerId: String? get() = youTubeId(trailerYouTubeId)
}

// People and search

@Serializable
data class PersonCredit(val item: ItemSummary, val role: CreditRole, val character: String? = null)

@Serializable
data class Person(
    val id: String,
    val name: String,
    val image: String? = null,
    val credits: List<PersonCredit> = emptyList(),
    /** An author's or narrator's biography. Absent from servers before 0.58. */
    val biography: String? = null,
)

@Serializable
data class PersonSummary(val id: String, val name: String, val image: String? = null, val credits: Int)

@Serializable
data class SearchResults(
    val titles: List<ItemSummary> = emptyList(),
    val episodes: List<ItemSummary> = emptyList(),
    val people: List<PersonSummary> = emptyList(),
    /** Albums by name (artists are among [titles]). Absent from servers before music search. */
    val albums: List<ItemSummary> = emptyList(),
    /** Tracks by name, each with its album's. Absent from servers before music search. */
    val tracks: List<SearchTrack> = emptyList(),
    /** Audiobooks, apart from [titles]. Absent from servers before 0.58. */
    val books: List<ItemSummary> = emptyList(),
    /** Book series by name. Absent from servers before 0.58. */
    val bookSeries: List<BookSeriesSearch> = emptyList(),
) {
    val isEmpty: Boolean get() = titles.isEmpty() && episodes.isEmpty() && people.isEmpty() && books.isEmpty() && bookSeries.isEmpty() && albums.isEmpty() && tracks.isEmpty()
}

@Serializable
data class SearchTrack(val item: ItemSummary, val album: String? = null)

// Home

@Serializable
data class HomeRow(
    val id: String,
    val title: String,
    val style: HomeRowStyle,
    val items: List<ItemSummary>,
    val link: String? = null,
    /** A `live` row's channels (`items` is empty then). Absent from servers before Live TV. */
    val channels: List<LiveChannel>? = null,
    /** A `playlists` row's content (`items` is empty then). Absent from servers before playlists. */
    val playlists: List<PlaylistSummary>? = null,
    /** A `mixes` row's content (`items` is empty then). Absent from servers before music mixes (0.23). */
    val mixes: List<MixSummary>? = null,
)

/** The id of the empty Home row that says where the New podcasts row goes ([Home.placesPodcasts]). */
const val HOME_PODCASTS_ROW_ID = "podcasts-new"

@Serializable
data class Home(
    val featured: List<ItemSummary>,
    val overviews: Map<String, String?> = emptyMap(),
    val rows: List<HomeRow>,
    /** What the first featured title resumes (the episode, for a show), when it's from Continue Watching. */
    val resume: ItemSummary? = null,
    /**
     * What each part-played featured title resumes, by its id. Absent from servers before 0.53. For a music library's
     * album (from 0.59): the track to carry on from, at its place when it was left half way, else from the start.
     */
    val resumes: Map<String, ItemSummary>? = null,
    /**
     * True: [rows] place the New podcasts row (an empty [HOME_PODCASTS_ROW_ID] row the app fills), and leave it out
     * when the profile switched it off. Absent from servers before 0.58, where the app put it after Continue watching.
     */
    val placesPodcasts: Boolean? = null,
    /** What Coming soon shows: episodes airing, films coming out. Empty when the row is switched off. */
    val upcoming: List<UpcomingItem> = emptyList(),
    /** How many downloads Sonarr and Radarr have under way, for Coming soon's heading. */
    val downloading: Int = 0,
) {
    /**
     * What a featured title's Play picks up from, when it's been started: the film itself, or a show's episode. A
     * server from before [resumes] says so only for the first.
     */
    fun resuming(item: ItemSummary): ItemSummary? {
        resumes?.let { return it[item.id] }
        return if (item.id == featured.firstOrNull()?.id) resume else null
    }
}

/** Something Sonarr or Radarr expects soon: an episode airing or a film coming out. */
@Serializable
data class UpcomingItem(
    val id: String,
    val kind: MediaKind,
    val title: String,
    /** The show, for an episode. */
    val seriesTitle: String? = null,
    val seasonNumber: Int? = null,
    val episodeNumber: Int? = null,
    @Serializable(with = InstantSerializer::class) val date: java.time.Instant,
    /** "Airs", "In cinemas", "Digital release" and the like. */
    val `when`: String = "",
    val poster: String? = null,
    val still: String? = null,
    /** The title in the library, when it's there already (a show with a new episode). */
    val libraryItemId: String? = null,
    val download: UpcomingDownload? = null,
    /** What it's about, when Sonarr or Radarr know. */
    val overview: String? = null,
    /** It's downloaded and ready to watch. */
    val available: Boolean? = null,
    /**
     * On Home's Coming soon row, a show's episodes on one day come as the first of them: how many, and the last one's
     * season and number. Absent from servers before 0.69, and for a single episode.
     */
    val episodeCount: Int? = null,
    val lastSeasonNumber: Int? = null,
    val lastEpisodeNumber: Int? = null,
)

/** How far a download of something coming has got, 0 to 1. */
@Serializable
data class UpcomingDownload(val progress: Double)

/** The card's title: the show or the film. */
val UpcomingItem.cardTitle: String get() = seriesTitle ?: title

/**
 * The card's second line: the episode ("S1E3 Title"), a show's episodes on one day ("S1E1–E7, 7 episodes", or
 * "7 episodes" across seasons) or how a movie comes out ("In cinemas").
 */
val UpcomingItem.cardDetail: String
    get() {
        if (kind != MediaKind.Episode) return `when`
        val count = episodeCount ?: 1
        if (count < 2) return episodeLine
        return episodesTogether(this, count, lastSeasonNumber, lastEpisodeNumber)
    }

/** The episode: "S1E3 Title". */
val UpcomingItem.episodeLine: String get() = "$code $title"

/**
 * Whose overview an about sheet shows, when it stands for several episodes ("S1E1 Pilot" over "S1E1–E7, 7
 * episodes"), so the first one's synopsis doesn't read as the whole season's. Null for one episode or a film.
 */
fun UpcomingItem.overviewHeading(detail: String): String? = if (kind == MediaKind.Episode && detail != episodeLine) episodeLine else null

/**
 * A show's episodes out together, from [first] on: "S1E1–E7, 7 episodes", or "9 episodes" when they span seasons or
 * skip some (E1, E3 and E7 aren't "E1–E7").
 */
fun episodesTogether(first: UpcomingItem, count: Int, lastSeason: Int?, lastEpisode: Int?): String =
    if (lastSeason == first.seasonNumber && (lastEpisode ?: 0) - (first.episodeNumber ?: 0) + 1 == count) {
        t(
            Words.episodeRange,
            "season" to (first.seasonNumber ?: 0).toString(), "episode" to (first.episodeNumber ?: 0).toString(),
            "last" to (lastEpisode ?: 0).toString(), "count" to count,
        )
    } else {
        t("{count, plural, one {# episode} other {# episodes}}", "count" to count)
    }

/** When it comes, in a word: "Tonight", "Tomorrow", "Friday" within a week, otherwise "Fri 7 Nov", as on the web. */
fun UpcomingItem.dayLabel(now: java.time.ZonedDateTime = java.time.ZonedDateTime.now()): String {
    val at = date.atZone(now.zone)
    val days = java.time.temporal.ChronoUnit.DAYS.between(now.toLocalDate(), at.toLocalDate())
    return when {
        days == 0L -> if (at.hour >= 17) t("Tonight") else t("Today")
        days == 1L -> t("Tomorrow")
        days == -1L -> t("Yesterday")
        days in 2..6 -> at.format(java.time.format.DateTimeFormatter.ofPattern("EEEE", io.github.flexarr.core.i18n.Localization.locale))
        else -> at.format(java.time.format.DateTimeFormatter.ofPattern("EEE d MMM", io.github.flexarr.core.i18n.Localization.locale))
    }
}

/** Whether this Home has the New podcasts row: not when the server places it and the profile switched it off. */
val Home.hasNewPodcasts: Boolean get() = placesPodcasts != true || rows.any { it.id == HOME_PODCASTS_ROW_ID }

/**
 * Whether each profile's last Home had the New podcasts row, so one that switched it off doesn't fetch the episodes
 * on every visit. Not known yet (the first Home, a server before 0.58, which always has it): they're fetched.
 */
class NewPodcastsMemory {
    private val had = java.util.concurrent.ConcurrentHashMap<String, Boolean>()

    /** Whether to fetch the episodes alongside [profileId]'s next Home, rather than only once it's known to want them. */
    fun fetchesAlongside(profileId: String?): Boolean = had[profileId.orEmpty()] ?: true

    fun remember(profileId: String?, home: Home) {
        had[profileId.orEmpty()] = home.hasNewPodcasts
    }
}

/** A place in Home's list: one of the server's rows, or the app's own New podcasts row. */
sealed interface HomeSlot {
    data class Row(val row: HomeRow) : HomeSlot
    data object NewPodcasts : HomeSlot
}

/**
 * Home's rows that [shows] keeps, with the New podcasts row where it goes: at the server's [HOME_PODCASTS_ROW_ID] row
 * when it [Home.placesPodcasts] (not at all without that row), otherwise after Continue watching (or first), as
 * before 0.58.
 */
fun Home.slots(shows: (HomeRow) -> Boolean): List<HomeSlot> {
    if (placesPodcasts == true) {
        return rows.mapNotNull { row ->
            when {
                row.id == HOME_PODCASTS_ROW_ID -> HomeSlot.NewPodcasts
                shows(row) -> HomeSlot.Row(row)
                else -> null
            }
        }
    }
    val shown = rows.filter { it.id != HOME_PODCASTS_ROW_ID && shows(it) }.map(HomeSlot::Row)
    val continuing = if (shown.firstOrNull()?.row?.id == "continue") 1 else 0
    return shown.take(continuing) + HomeSlot.NewPodcasts + shown.drop(continuing)
}

// Playback

@Serializable
data class DeviceProfile(
    val client: String,
    val containers: List<String>,
    val videoCodecs: List<String>,
    val audioCodecs: List<String>,
    val hdr: Boolean,
    val maxHeight: Int,
    val maxAudioChannels: Int,
    val maxBitrate: Long,
    /** Converted streams come as HLS in fragmented MP4, which carries FLAC and Dolby Atmos. */
    val fmp4: Boolean? = null,
    val dolbyVision: Boolean? = null,
    val hdr10: Boolean? = null,
    val hlg: Boolean? = null,
)

@Serializable
data class PlaybackRequest(
    val itemId: String,
    val profile: DeviceProfile,
    /** Omit to let the server pick the resume point; 0 starts from the beginning. */
    val startPositionSeconds: Double? = null,
    /** This player's previous session, which the new one takes over from. */
    val replacesSessionId: String? = null,
    /** With a show's id, a random episode starts; with an episode's, its `next` is a random one. */
    val shuffle: Boolean? = null,
    /** The file the session played, when opening the same title again (another audio track, moved subtitles). */
    val fileId: String? = null,
    val audioStreamIndex: Int? = null,
    /** A subtitle track's key, or "off"; null lets the server choose by the profile's preferences. */
    val subtitleKey: String? = null,
    /** Convert it even though the device says it can play the file (it turned out it couldn't). */
    val forceTranscode: Boolean? = null,
    /** Getting a title ready before Play (the next episode, a page being looked at): it never ends another screen. */
    val prepare: Boolean? = null,
    /** A name for this device, for a book's "Jump to … from {device}?" elsewhere. Servers before 0.58 ignore it. */
    val deviceName: String? = null,
    /** How fast media reaches this device lately, in bits per second (docs/fast-start.md). Servers before 0.59 ignore it. */
    val measuredBitrate: Long? = null,
    /** The file as it is (the Quality menu's Original): no away-from-home limit, no ladder. Servers before 0.67 ignore it. */
    val original: Boolean? = null,
    /** At most this tall a picture and this many bits per second (the Quality menu's 1080p, 720p, 480p, or a step down). */
    val maxHeight: Int? = null,
    val maxBitrate: Long? = null,
)

@Serializable
data class AudioTrack(
    val index: Int,
    val label: String,
    val codec: String,
    val language: String? = null,
    val channels: Int? = null,
    val isDefault: Boolean = false,
)

@Serializable
data class SubtitleTrack(
    val key: String,
    val label: String,
    val codec: String,
    val language: String? = null,
    val isForced: Boolean = false,
    val isDefault: Boolean = false,
    /** Text the player draws itself (from [url], WebVTT); picture-based ones have to be burned into the picture. */
    val isText: Boolean,
    val url: String? = null,
    /** A subtitle file beside the video (rather than one inside it): only these can be re-synced. Absent from servers before 0.53. */
    val isExternal: Boolean? = null,
    /**
     * Styled (ASS/SSA) subtitles as authored, for a player that draws their places and colours itself. Relative to the
     * server, like [url]; not shifted by the title's subtitle delay. Absent from servers before 0.53, and for plain text.
     */
    val styledUrl: String? = null,
) {
    /** DVB teletext, as European broadcasts carry subtitles: the page they're read from can be chosen. */
    val isTeletext: Boolean get() = codec == "dvb_teletext"
}

/** Teletext subtitles, which the server converts to WebVTT (Media3 can't read teletext itself). */
object Teletext {
    /**
     * The caption pages broadcasters use most, as the iPhone offers them: 888 (the UK, Ireland, the Netherlands), 777
     * and 150 (Germany and elsewhere), 801 (Sweden).
     */
    val pages = listOf(888, 777, 150, 801)

    /** Servers from 0.55 read a chosen page; older ones only the pages the broadcast marks as subtitles. */
    fun canChoosePage(serverVersion: String?): Boolean = serverVersion != null && ServerVersion.atLeast(serverVersion, 0, 55)

    /** [url] (a track's WebVTT) read from [page] instead, or as it is with none. */
    fun url(url: String, page: Int?): String =
        if (page == null) url else url + (if ('?' in url) '&' else '?') + "page=$page"
}

@Serializable
data class Marker(
    val type: MarkerType,
    val start: Double,
    val end: Double,
)

@Serializable
data class PlaybackInfo(
    val sessionId: String,
    val method: PlaybackMethod,
    /** Relative to the server; resolve with `FlexarrClient.url`. Needs no API key. */
    val url: String,
    val durationSeconds: Double,
    /** Where to start: the resume point, or what the request asked for. */
    val startPositionSeconds: Double,
    val markers: List<Marker> = emptyList(),
    val item: ItemSummary,
    val ancestors: List<ItemSummary> = emptyList(),
    val next: ItemSummary? = null,
    /** The episode before this one, in order: null on shuffle, for the first episode, and from servers before it. */
    val previous: ItemSummary? = null,
    val transcodeSummary: String? = null,
    /** The profile's auto-play and skip preferences. Absent from servers before they existed. */
    val preferences: PlaybackPreferences? = null,
    /** A short hash of `sessionId`, for logs. Absent from older servers. */
    val playbackId: String? = null,
    val fileId: String? = null,
    val audioTracks: List<AudioTrack> = emptyList(),
    val selectedAudioIndex: Int? = null,
    val subtitles: List<SubtitleTrack> = emptyList(),
    /** What the server chose to show: the profile's preference, or the viewer's last pick for this title or show. */
    val selectedSubtitleKey: String? = null,
    /** The chosen subtitles are drawn into the picture by the server (picture-based ones). */
    val subtitleBurnedIn: Boolean = false,
    /** This title's subtitles are shown this many seconds later (earlier when negative). The server shifts them. */
    val subtitleDelaySeconds: Double? = null,
    /**
     * The file's sound is played this many seconds later (earlier when negative), for the whole household. Absent from
     * servers before 0.53, which can't move it.
     */
    val audioDelaySeconds: Double? = null,
    /** The server's stream already has the sound moved by [audioDelaySeconds]. Absent from servers before 0.53. */
    val audioDelayInStream: Boolean? = null,
    /** The speed this profile watches the show at (null: normal). Absent from servers before 0.53. */
    val speed: Double? = null,
    /**
     * The server can find subtitles for this title (through Bazarr), and re-sync the ones beside its file. Absent from
     * servers before 0.53.
     */
    val canSearchSubtitles: Boolean? = null,
    /** A book's files on its timeline, chapters, bookmarks and place. Absent from servers before 0.58. */
    val book: BookManifest? = null,
    /**
     * What a converted or repackaged stream is, as fields to word in the language shown ([transcodeSummary] is the
     * server's English). Null when the file plays as it is. Absent from servers before 0.66.
     */
    val stream: StreamSummary? = null,
    /**
     * The stream holds several qualities the player moves between by itself (the ladder), so it isn't stepped down by
     * the app. Absent from servers before 0.67.
     */
    val adaptive: Boolean? = null,
    /** The file's average bitrate in bits per second. Absent from servers before 0.67. */
    val fileBitrate: Long? = null,
) {
    /** The server keeps audio offsets and show speeds (0.53 and later). */
    val hasPlayerControls: Boolean get() = audioDelaySeconds != null
}

/**
 * How a profile likes to watch: auto-play the next episode, and what to skip without asking. The four switches are
 * always sent, even at their defaults: the server reads one that's missing as off.
 */
@OptIn(ExperimentalSerializationApi::class)
@Serializable
data class PlaybackPreferences(
    @EncodeDefault val autoPlayNext: Boolean = true,
    @EncodeDefault val skipIntros: Boolean = false,
    @EncodeDefault val skipRecaps: Boolean = false,
    @EncodeDefault val skipCredits: Boolean = false,
    /** Absent from servers before subtitle sizes; left out when saving, the server keeps the profile's own. */
    val subtitleSize: SubtitleSize? = null,
    /** How high subtitles sit over the picture. Absent from servers before 0.53; left out when saving, it's kept. */
    val subtitlePosition: SubtitlePosition? = null,
    /** In films wider than the screen, subtitles go in the black bar below the picture. Absent from servers before 0.53. */
    val subtitlesInBlackBars: Boolean? = null,
    /**
     * Books and podcast episodes in progress join Continue watching (on unless switched off). Absent from servers
     * before 0.58; left out when saving, the server keeps the profile's own.
     */
    val listeningInContinue: Boolean? = null,
)

/** What Home's Continue watching may also hold, for an app that can play it from there: `?listening=books,podcasts`. */
enum class ContinueListening(val raw: String) {
    Books("books"), Podcasts("podcasts");

    companion object {
        /** The query's value, in a steady order. */
        fun query(kinds: Set<ContinueListening>): String = entries.filter { it in kinds }.joinToString(",") { it.raw }
    }
}

@Serializable(with = SubtitleSize.Serializer::class)
enum class SubtitleSize(override val raw: String, private val english: String, val percent: Int) : ForwardCompatibleEnum {
    Small("Small", tk("Small"), 80), Standard("Standard", tk("Standard"), 100), Large("Large", tk("Large"), 125),
    ExtraLarge("ExtraLarge", tk("Extra large"), 150), Unknown("", tk("Standard"), 100);

    val label: String get() = t(english)

    object Serializer : ForwardCompatibleEnumSerializer<SubtitleSize>("SubtitleSize", entries, Unknown)

    companion object {
        val choices = listOf(Small, Standard, Large, ExtraLarge)
    }
}

@Serializable(with = SubtitlePosition.Serializer::class)
enum class SubtitlePosition(override val raw: String, private val english: String) : ForwardCompatibleEnum {
    Bottom("Bottom", tk("Bottom")), Raised("Raised", tk("Raised")), Higher("Higher", tk("Higher")), Top("Top", tk("Top")), Unknown("", tk("Bottom"));

    val label: String get() = t(english)

    /**
     * How far above the picture's foot the bottom of a subtitle sits, as a share of the picture's height (as the web
     * player places them); null at the top.
     */
    val lift: Float?
        get() = when (this) {
            Bottom, Unknown -> 0.08f
            Raised -> 0.16f
            Higher -> 0.26f
            Top -> null
        }

    object Serializer : ForwardCompatibleEnumSerializer<SubtitlePosition>("SubtitlePosition", entries, Unknown)

    companion object {
        val choices = listOf(Bottom, Raised, Higher, Top)
    }
}

@Serializable
internal data class SubtitleChoice(val key: String)

@Serializable
internal data class SecondsBody(val seconds: Double)

@Serializable
internal data class SpeedBody(val speed: Double)

@Serializable
internal data class ProgressReport(val positionSeconds: Double, val paused: Boolean, val ended: Boolean)

@Serializable
internal data class WatchedRequest(val watched: Boolean)

/** No `fileId` goes back to the automatic pick. */
@Serializable
internal data class VersionRequest(val fileId: String?)

// Pairing and sign-in

/** A code for connecting this device, shown on screen for someone to approve. */
@Serializable
data class PairingStart(
    /** The device's secret handle for polling; never shown. */
    val id: String,
    /** What a person approves, e.g. "K7M-Q4X". */
    val code: String,
    val expiresAt: String,
)

/** GET /setup: a new server that nobody has set up in a browser yet. */
@Serializable
data class SetupStatus(
    val open: Boolean,
    /** Setting up asks for the code in the server's log. Absent from servers before 0.52. */
    val codeRequired: Boolean? = null,
    /** The server's id, as [SystemStatus.serverId]; anyone may ask for it. Absent from servers before 0.55. */
    val serverId: String? = null,
    /** Asked with a challenge, the answer showing the server holds the app's key (see [ServerProof]). Absent from servers before 0.67. */
    val proof: String? = null,
)

@Serializable
data class PairingStatus(
    /** "waiting", "approved" or "expired". */
    val status: String,
    /** Set once, when approved: this device's own token, sent as the API key from then on. */
    val apiKey: String? = null,
    /** With "expired": the main profile chose "Don't allow". Absent from servers before 0.56. */
    val declined: Boolean = false,
)

@Serializable
internal data class PairingStartBody(val deviceName: String, val stopsWhenDeclined: Boolean)

/** What `/me` says about this client. */
@Serializable
data class SignInInfo(
    val profileId: String,
    /** "api-key" (the server's key itself), "device" (this device's own token), "tailscale" or "local". */
    val method: String,
    /** May manage the server now: the API key, or the main profile on a sign-in where its PIN was given lately. */
    val isAdmin: Boolean,
    /** The main profile is chosen, but managing the server takes its PIN first ([FlexarrClient.unlockAdmin]). Absent before 0.56. */
    val canUnlock: Boolean = false,
    /** The main profile has no PIN yet, so managing the server can't be unlocked until it's given one in a browser. Absent before 0.56. */
    val adminPinMissing: Boolean = false,
    /** When managing the server takes the PIN again on this sign-in; null for the API key, or when it isn't unlocked. */
    val unlockedUntil: String? = null,
    /** The profile is a child's: the kids app. Absent from servers before 0.56. */
    val isKids: Boolean = false,
    /** The profile's age limit on the UK's steps (0 is U, 8 PG, then 12, 15, 18); null, none. Absent from servers before 0.56. */
    val maxRatingAge: Int? = null,
    /** This device is locked to kids profiles until the admin PIN releases it. Absent from servers before 0.56. */
    val kidsLock: Boolean = false,
    /** A family guest's device: it stays on its invite's profile and has no household devices. Absent from servers before 0.57. */
    val isGuest: Boolean? = null,
    /** The profile's chosen language (a BCP 47 code); null follows the device. Absent from servers before 0.61. */
    val language: String? = null,
    /**
     * Nobody has chosen who's watching on this device yet, and being the main profile takes its own PIN: ask, even with
     * one profile, and choosing is all the server allows until then. Absent from servers before 0.63.
     */
    val chooseProfile: Boolean = false,
    /**
     * The server's address on its home network ("http://192.168.1.20:8383/"), for a household device that joined by
     * invite (an away sign-in) only: it may use that while it answers, and the tunnel when it doesn't. Null for guests,
     * a server in Docker, or when the server can't tell. Absent from servers before 0.67.
     */
    val homeUrl: String? = null,
) {
    /** The main profile, unlocked or not: it's asked to let devices in (allowing takes its PIN while locked). */
    val isMainProfile: Boolean get() = isAdmin || canUnlock
}

@Serializable
internal data class AdminUnlockRequest(val pin: String)

/** What unlocking says: until when, or null for the API key, which always may. */
@Serializable
data class AdminUnlock(val unlockedUntil: String? = null)

@Serializable
internal data class DeviceToken(val token: String)

// Profiles

/** A person in the household: their own watch history, Continue Watching and (optionally) a PIN. */
@Serializable
data class Profile(
    val id: String,
    val name: String,
    /** "#a9c2ec"; the circle behind the initial when there's no picture. */
    val color: String,
    val hasPin: Boolean = false,
    val isMain: Boolean = false,
    /**
     * Choosing it here asks for a PIN: its own, or for the main profile where the owner didn't sign in, the admin PIN
     * (see [asksAdminPin]). Absent from servers before 0.56, where [hasPin] says.
     */
    val asksPin: Boolean? = null,
    /** The PIN choosing it here asks for is the admin PIN, not its own. Absent from servers before 0.57: see [takesAdminPin]. */
    val asksAdminPin: Boolean? = null,
    /** The profile the request that fetched this list acted for. */
    val isCurrent: Boolean = false,
    /** The picture's server-relative URL, or null to show the initial on the colour. */
    val image: String? = null,
    /**
     * The order of the libraries in every app's menu: library ids, and "live-tv" for apps that list Live TV among them.
     * Empty: by name. Absent from servers before 0.54, which can't save one.
     */
    val libraryOrder: List<String>? = null,
    /** Its age limit on the UK's steps (0 is U, 8 PG, then 12, 15, 18); null, none. Absent from servers before 0.56. */
    val maxRatingAge: Int? = null,
    /** A child's profile: the kids app, and leaving it takes the admin PIN. Absent from servers before 0.56. */
    val isKids: Boolean = false,
    /**
     * The menu items it leaves out of every app's menu (see [MenuItem]); they stay reachable from Home, links and
     * widgets. Values this app doesn't know mean nothing. Null: nothing hidden. Absent from servers before 0.58.
     */
    val hiddenNavigation: List<String>? = null,
) {
    val initial: String get() = name.trim().firstOrNull()?.uppercase() ?: "?"

    /** Whether it leaves [item] (one of [MenuItem]'s) out of the menu. */
    fun hidesFromMenu(item: String): Boolean = hiddenNavigation.orEmpty().any { it.equals(item, ignoreCase = true) }

    /** Has an age limit: Discover, Coming Soon and requests aren't for it, since their titles have no age to check. */
    val hasAgeLimit: Boolean get() = maxRatingAge != null

    /** Whether choosing it here takes its PIN. */
    val takesPin: Boolean get() = asksPin ?: hasPin

    /**
     * Whether the PIN choosing it here takes is the admin PIN: as the server says, or on older servers for a main
     * profile with no PIN of its own (the only one there it could be).
     */
    val takesAdminPin: Boolean get() = asksAdminPin ?: (isMain && !hasPin)
}

/**
 * The order to save after the libraries [shown] here were rearranged: [saved] with the shown ones' places refilled in
 * their new order, so what isn't shown here ("live-tv", libraries this app leaves out) keeps its place among them. Shown
 * ones the saved order didn't mention yet go at the end.
 */
fun libraryOrder(saved: List<String>, shown: List<String>): List<String> {
    val isShown = shown.map { it.lowercase() }.toSet()
    val next = shown.iterator()
    val order = saved.map { if (it.lowercase() in isShown && next.hasNext()) next.next() else it }
    return order + next.asSequence().toList()
}

/** Live TV's place in a profile's library order. */
const val LIVE_TV_ORDER_ID = "live-tv"

/** The menu items a profile can leave out of the menus ([Profile.hiddenNavigation]). */
object MenuItem {
    const val WATCHLIST = "watchlist"
    const val COLLECTIONS = "collections"
    const val PLAYLISTS = "playlists"
    const val LIVE_TV = LIVE_TV_ORDER_ID
    const val DISCOVER = "discover"
    const val UPCOMING = "upcoming"
}

/**
 * [entries] in the order of [saved] (ids compared ignoring case); any it doesn't mention, such as a new library, after
 * them as they came. As FlexarrKit's LibraryOrder.sorted.
 */
fun <T> sortedByLibraryOrder(entries: List<T>, saved: List<String>, id: (T) -> String): List<T> {
    val rank = HashMap<String, Int>()
    saved.forEachIndexed { index, entry -> rank.putIfAbsent(entry.lowercase(), index) }
    return entries.withIndex().sortedBy { (index, entry) -> rank[id(entry).lowercase()] ?: (saved.size + index) }.map { it.value }
}

/** What choosing a profile returns: the token to send as `X-Flexarr-Profile` from then on. */
@Serializable
data class ProfileSelection(val token: String, val profile: Profile)

@Serializable
internal data class SelectProfileRequest(val pin: String?, val parentPin: String? = null)

@Serializable
internal data class KidsLockRequest(val pin: String?, val profileId: String? = null)

@Serializable
internal data class ForgotPinRequest(val adminPin: String)

@Serializable
internal data class LibraryOrderRequest(val order: List<String>)

/** The class of a picture [width]×[height] as the server names it (VersionRules.ResolutionLabel); null knowing neither. */
fun resolutionClass(width: Int?, height: Int?): String? = when {
    width == null && height == null -> null
    (width ?: 0) >= 3200 || (height ?: 0) >= 1800 -> "4K"
    (width ?: 0) >= 1800 || (height ?: 0) >= 1000 -> "1080p"
    (width ?: 0) >= 1200 || (height ?: 0) >= 700 -> "720p"
    else -> "SD"
}
