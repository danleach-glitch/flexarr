import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router'
import { describe, expect, it } from 'vitest'
import type { HomeRow, UpcomingItem } from '../api/client'
import { AudioPlayerProvider } from '../hooks/audioPlayer'
import { HomeRows } from './HomeRows'

const comingSoon: HomeRow = { id: 'upcoming', title: 'Coming soon', style: 'upcoming', items: [], link: null }
const dune: UpcomingItem = {
  id: 'radarr-Radarr-1', kind: 'Movie', title: 'Dune: Part Three', seriesTitle: null, seasonNumber: null, episodeNumber: null,
  date: new Date(Date.now() + 3 * 86_400_000).toISOString(), when: 'Digital release', overview: null, poster: null, still: null,
  libraryItemId: null, available: false, download: null,
}

function rows(upcoming?: UpcomingItem[]) {
  return render(
    <AudioPlayerProvider>
      <MemoryRouter>
        <HomeRows rows={[comingSoon]} upcoming={upcoming} />
      </MemoryRouter>
    </AudioPlayerProvider>,
  )
}

describe("A library Browse's Coming soon row", () => {
  it('shows what is on its way, with See all opening Coming soon', () => {
    rows([dune])
    expect(screen.getAllByText('Dune: Part Three').length).toBeGreaterThan(0)
    expect(screen.getByRole('link', { name: /Coming soon/ })).toHaveAttribute('href', '/upcoming')
  })

  it("shows a show's episodes on one day as one card, with the range", () => {
    rows([{ ...dune, id: 'sonarr-Sonarr-1', kind: 'Episode', title: 'Pilot', seriesTitle: 'Trinity', seasonNumber: 1, episodeNumber: 1, episodeCount: 7, lastSeasonNumber: 1, lastEpisodeNumber: 7 }])
    expect(screen.getByText('S1E1–E7, 7 episodes')).toBeInTheDocument()
  })

  it('says just how many when the episodes skip some', () => {
    rows([{ ...dune, id: 'sonarr-Sonarr-1', kind: 'Episode', title: 'Pilot', seriesTitle: 'Trinity', seasonNumber: 1, episodeNumber: 1, episodeCount: 5, lastSeasonNumber: 1, lastEpisodeNumber: 7 }])
    expect(screen.getByText('5 episodes')).toBeInTheDocument()
  })

  it('is left out with nothing on its way', () => {
    rows()
    expect(screen.queryByText('Coming soon')).not.toBeInTheDocument()
  })
})
