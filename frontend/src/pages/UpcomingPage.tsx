import { useState, type ReactNode } from 'react'
import { Link } from 'react-router'
import { getDownloads, getUpcoming, imageUrl, type Download, type DownloadState, type UpcomingItem } from '../api/client'
import { PageError, PageLoading } from '../components/PageStatus'
import { useApi } from '../hooks/useApi'
import { useIsAdmin } from '../hooks/sessionContext'
import { friendlyTimeLeft, timeLabel } from '../lib/dates'
import { episodeCode } from '../lib/format'
import { webLink } from '../lib/links'
import { locale, t, Words } from '../i18n'

/** Yesterday (for what just arrived) and four weeks ahead. */
const DAYS = 30

const dayKey = (d: Date) => d.toDateString()

export function UpcomingPage() {
  // The day the page opened: read once, so every render lays out the same days.
  const [today] = useState(() => new Date())
  const calendarDays = Array.from({ length: DAYS }, (_, i) => new Date(today.getFullYear(), today.getMonth(), today.getDate() - 1 + i))
  const daysAhead = Math.ceil((calendarDays[calendarDays.length - 1].getTime() - today.getTime()) / 86_400_000) + 1
  const upcoming = useApi((signal) => getUpcoming(daysAhead, signal), [daysAhead])
  const downloads = useApi(getDownloads, [])
  const admin = useIsAdmin()

  const byDay = new Map<string, UpcomingItem[]>()
  for (const item of upcoming.data ?? []) {
    const key = dayKey(new Date(item.date))
    byDay.set(key, [...(byDay.get(key) ?? []), item])
  }
  const todayKey = dayKey(today)

  return (
    <div className="upcoming-page">
      <header className="library-header">
        <div>
          <h1>{t(Words.comingSoon)}</h1>
          <p className="muted">
            {admin ? t('What Sonarr and Radarr expect over the next few weeks. Anything you don’t have yet opens in Sonarr or Radarr.') : t('What’s due over the next few weeks.')}
          </p>
        </div>
      </header>

      {downloads.data && downloads.data.length > 0 && (
        <section className="downloads">
          <h2>{t('Downloading now')}</h2>
          <ul>
            {downloads.data.map((d) => (
              <DownloadRow key={d.id} download={d} />
            ))}
          </ul>
        </section>
      )}

      {!upcoming.data && (upcoming.error ? <PageError error={upcoming.error} onRetry={upcoming.reload} /> : <PageLoading />)}

      {upcoming.data && upcoming.data.length === 0 && <p className="muted">{t('Nothing is scheduled. Monitored shows and movies will appear here as their dates approach.')}</p>}

      {upcoming.data && upcoming.data.length > 0 && (
        <ol className="day-rows" aria-label={t('Release calendar')}>
          {calendarDays.map((d) => {
            const key = dayKey(d)
            const items = byDay.get(key) ?? []
            const past = d < new Date(today.getFullYear(), today.getMonth(), today.getDate())
            return (
              <li
                key={key}
                className="day-row"
                data-today={key === todayKey || undefined}
                data-past={past || undefined}
                data-empty={items.length === 0 || undefined}
                data-week-start={d.getDay() === 1 || undefined}
              >
                <h2 className="day-row-date">
                  <span className="day-row-weekday">{key === todayKey ? t('Today') : d.toLocaleDateString(locale(), { weekday: 'short' })}</span>
                  <span className="day-row-day">{d.toLocaleDateString(locale(), { day: 'numeric', month: 'short' })}</span>
                </h2>
                {items.length > 0 ? (
                  <div className="day-row-entries">
                    {groupBySeries(items).map((group) => (
                      <CalendarEntry key={group[0].id} items={group} />
                    ))}
                  </div>
                ) : (
                  <span className="muted day-row-nothing">{t('Nothing scheduled')}</span>
                )}
              </li>
            )
          })}
        </ol>
      )}
    </div>
  )
}

/** A show's episodes on the same day (a whole season dropping at once) share one entry. */
function groupBySeries(items: UpcomingItem[]) {
  const groups = new Map<string, UpcomingItem[]>()
  for (const item of items) {
    // By title and which show it is (in the library, else its poster), so two shows called "Ghosts" stay apart.
    const key = item.kind === 'Episode' && item.seriesTitle ? `series:${item.seriesTitle}:${item.libraryItemId ?? item.poster ?? ''}` : item.id
    groups.set(key, [...(groups.get(key) ?? []), item])
  }
  return [...groups.values()]
}

function CalendarEntry({ items }: { items: UpcomingItem[] }) {
  const [item] = items
  const last = items[items.length - 1]
  const many = items.length > 1
  const sameSeason = items.every((i) => i.seasonNumber === item.seasonNumber)
  const episodes = t('{count, plural, one {# episode} other {# episodes}}', { count: items.length })
  const label = !many
    ? subtitle(item)
    : sameSeason
      ? t('{range}, {episodes}', {
          range: episodeCode({ seasonNumber: item.seasonNumber, episodeNumber: item.episodeNumber, episodeNumberEnd: last.episodeNumber ?? null, airDate: null }),
          episodes,
        })
      : episodes
  const ready = items.every((i) => i.available)
  const state = many ? (ready ? t('Ready to watch') : items.some((i) => i.download) ? t('Downloading') : null) : status(item)
  return (
    <EntryLink item={item} className="calendar-entry" data-ready={ready || undefined}>
      <span className="calendar-poster">{item.poster && <img src={imageUrl(item.poster, 92)} alt="" loading="lazy" />}</span>
      <span className="calendar-text">
        <strong>{item.seriesTitle ?? item.title}</strong>
        <span>{label}</span>
        <span className="muted">{state ?? (item.kind === 'Episode' ? timeLabel(item.date) : null)}</span>
      </span>
    </EntryLink>
  )
}

/** Into Flexarr if it's in the library, otherwise to its page in Sonarr or Radarr. */
function EntryLink({ item, className, children, ...rest }: { item: UpcomingItem; className: string; children: ReactNode; 'data-ready'?: true }) {
  if (item.libraryItemId)
    return (
      <Link to={`/item/${item.libraryItemId}`} className={className} {...rest}>
        {children}
      </Link>
    )
  const manage = webLink(item.manageUrl)
  if (manage)
    return (
      <a href={manage} target="_blank" rel="noreferrer" className={className} title={t('Open in {app}', { app: sourceName(item) })} {...rest}>
        {children}
      </a>
    )
  return (
    <div className={className} {...rest}>
      {children}
    </div>
  )
}

function subtitle(item: UpcomingItem) {
  return item.kind === 'Episode'
    ? `${episodeCode({ seasonNumber: item.seasonNumber, episodeNumber: item.episodeNumber, episodeNumberEnd: null, airDate: null })} ${item.title}`
    : item.when
}

function status(item: UpcomingItem) {
  if (item.available) return t('Ready to watch')
  if (item.download) return t('Downloading, {percent}%', { percent: Math.round(item.download.progress * 100) })
  return null
}

/** The instance's name, or the app it must be in: episodes come from Sonarr, films from Radarr. */
function sourceName(item: { source?: string | null; kind: string }) {
  return item.source ?? (item.kind === 'Episode' ? 'Sonarr' : 'Radarr')
}

function DownloadRow({ download: d }: { download: Download }) {
  const { text, attention } = downloadStatus(d.state)
  return (
    <li className="download">
      <span className="download-poster">{d.poster && <img src={imageUrl(d.poster, 92)} alt="" />}</span>
      <span className="download-text">
        <strong>{d.seriesTitle ?? d.title}</strong>
        {d.seriesTitle && (
          <span className="muted">
            {episodeCode({ seasonNumber: d.seasonNumber, episodeNumber: d.episodeNumber, episodeNumberEnd: null, airDate: null })} {d.title}
          </span>
        )}
      </span>
      <span className="download-meter">
        <span className="scan-track">
          <span style={{ width: `${d.state.progress * 100}%` }} />
        </span>
        {attention && webLink(d.manageUrl) ? (
          <a className="download-attention" href={webLink(d.manageUrl)} target="_blank" rel="noreferrer">
            {t('Needs attention: open {app}', { app: sourceName(d) })}
          </a>
        ) : (
          <span className={attention ? 'download-attention' : 'muted'}>{attention ? t('Needs attention in {app}', { app: sourceName(d) }) : text}</span>
        )}
      </span>
    </li>
  )
}

/** What a queue entry is doing, in plain words. Finished downloads can sit waiting for Sonarr/Radarr to import them. */
function downloadStatus(state: DownloadState): { text: string; attention?: true } {
  const status = state.status?.toLowerCase() ?? ''
  if (status.includes('blocked') || status.includes('failed') || status.includes('warning')) return { text: '', attention: true }
  if (state.progress >= 0.999 || status.includes('importpending') || status.includes('importing')) return { text: t('Downloaded, waiting to be imported') }
  if (status.includes('paused')) return { text: t('Paused at {percent}%', { percent: Math.round(state.progress * 100) }) }
  if (status.includes('queued') || status.includes('delay')) return { text: t('Queued') }
  const left = friendlyTimeLeft(state.timeLeft)
  return { text: left ? t('{percent}%, {left}', { percent: Math.round(state.progress * 100), left }) : t('{percent}%', { percent: Math.round(state.progress * 100) }) }
}
