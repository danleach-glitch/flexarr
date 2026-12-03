import type { RequestDestination } from '../api/client'
import type { Library, LibraryType } from '../api/types'
import { t } from '../i18n'

/** The libraries a profile's requests of one kind could go to: those Seerr can add to that it can see. */
export function requestChoices(destinations: RequestDestination[], mediaType: RequestDestination['mediaType'], hiddenLibraryIds: string[]) {
  return destinations.filter((d) => d.mediaType === mediaType && !hiddenLibraryIds.includes(d.id))
}

/**
 * Where a profile's requests of a kind go when it hasn't chosen (or its choice is gone): Seerr's default library if
 * the profile sees it, else the first it sees. The server picks the same way.
 */
export function requestFallback<T extends { isDefault: boolean }>(choices: T[]): T | undefined {
  return choices.find((d) => d.isDefault) ?? choices[0]
}

/**
 * Whether the profile is kept out of a library of this type, so its requests are steered to one it sees rather than
 * left to Seerr (or Lidarr). Live TV's recordings don't count: requests never go there. The server decides the same way.
 */
export function hidesLibraryOf(libraries: Pick<Library, 'id' | 'name' | 'type'>[], type: LibraryType, hiddenLibraryIds: string[]) {
  return libraries.some((l) => l.type === type && hiddenLibraryIds.includes(l.id) && !(type === 'TvShows' && l.name === 'Recordings'))
}

/** Whether there's anything to choose: two or more libraries of a kind. */
export function hasRequestChoice(destinations: RequestDestination[], hiddenLibraryIds: string[]) {
  return (['tv', 'movie'] as const).some((t) => requestChoices(destinations, t, hiddenLibraryIds).length > 1)
}

export const requestRows = [
  {
    mediaType: 'tv',
    libraryType: 'TvShows',
    key: 'requestShowsLibraryId',
    get label() {
      return t('New shows go to')
    },
    get help() {
      return t('The library a show is added to when you request it.')
    },
  },
  {
    mediaType: 'movie',
    libraryType: 'Movies',
    key: 'requestFilmsLibraryId',
    get label() {
      return t('New movies go to')
    },
    get help() {
      return t('The library a movie is added to when you request it.')
    },
  },
] as const
