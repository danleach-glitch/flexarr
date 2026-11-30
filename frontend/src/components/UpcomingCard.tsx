import { Link } from 'react-router'
import { imageUrl, type UpcomingItem } from '../api/client'
import { dayLabel } from '../lib/dates'
import { episodeCode } from '../lib/format'
import { t } from '../i18n'

/** An episode airing or a film releasing soon, from Sonarr and Radarr. */
export function UpcomingCard({ item }: { item: UpcomingItem }) {
  const body = (
    <>
      <div className="card-frame">
        <div className="artwork artwork-wide">
          {item.still ? <img src={imageUrl(item.still, 500)} alt="" loading="lazy" /> : <span className="artwork-fallback">{item.seriesTitle ?? item.title}</span>}
        </div>
        <span className="upcoming-when">{dayLabel(item.date)}</span>
        {item.download && (
          <span className="progress" aria-label={t('Downloading, {percent}%', { percent: Math.round(item.download.progress * 100) })}>
            <span style={{ width: `${item.download.progress * 100}%` }} />
          </span>
        )}
      </div>
      <span className="card-title">{item.seriesTitle ?? item.title}</span>
      <span className="card-subtitle">
        {subtitle(item)}
      </span>
    </>
  )
  return item.libraryItemId ? (
    <Link to={`/item/${item.libraryItemId}`} className="card wide-card upcoming-card">
      {body}
    </Link>
  ) : (
    <div className="card wide-card upcoming-card">{body}</div>
  )
}

/** "S1E3 Title"; a show's episodes on one day as "S1E1–E7, 7 episodes" (or "7 episodes" across seasons); a film's release. */
function subtitle(item: UpcomingItem) {
  if (item.kind !== 'Episode') return item.when
  const count = item.episodeCount ?? 1
  if (count < 2) return `${episodeCode({ seasonNumber: item.seasonNumber, episodeNumber: item.episodeNumber, episodeNumberEnd: null, airDate: null })} ${item.title}`
  const episodes = t('{count, plural, one {# episode} other {# episodes}}', { count })
  return item.lastSeasonNumber === item.seasonNumber
    ? t('{range}, {episodes}', {
        range: episodeCode({ seasonNumber: item.seasonNumber, episodeNumber: item.episodeNumber, episodeNumberEnd: item.lastEpisodeNumber ?? null, airDate: null }),
        episodes,
      })
    : episodes
}
