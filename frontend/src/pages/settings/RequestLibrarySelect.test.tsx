import { fireEvent, render, screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import type { RequestDestination } from '../../api/client'
import { hasRequestChoice, hidesLibraryOf, requestChoices, requestFallback } from '../../lib/requestLibraries'
import { RequestLibraryOnly, RequestLibrarySelect } from './RequestLibrarySelect'

const destinations: RequestDestination[] = [
  { id: 'tv', name: 'TV Shows', mediaType: 'tv', isDefault: true },
  { id: 'claire', name: 'Claire’s Shows', mediaType: 'tv', isDefault: false },
  { id: 'films', name: 'Movies', mediaType: 'movie', isDefault: true },
]

describe('where requests go', () => {
  it('offers a choice only with two libraries of a kind the profile can see', () => {
    expect(hasRequestChoice(destinations, [])).toBe(true)
    expect(hasRequestChoice(destinations, ['claire'])).toBe(false)
    expect(requestChoices(destinations, 'movie', []).map((d) => d.id)).toEqual(['films'])
  })

  it('saves a library, and Seerr’s default as no choice at all', () => {
    const onChange = vi.fn()
    render(<RequestLibrarySelect label="New shows go to" choices={requestChoices(destinations, 'tv', [])} value={null} onChange={onChange} />)
    const select = screen.getByLabelText<HTMLSelectElement>('New shows go to')
    expect(select.value).toBe('tv')

    fireEvent.change(select, { target: { value: 'claire' } })
    fireEvent.change(select, { target: { value: 'tv' } })
    expect(onChange.mock.calls).toEqual([['claire'], [null]])
  })

  it('shows Seerr’s default when the chosen library is no longer one of the choices', () => {
    render(<RequestLibrarySelect label="New shows go to" choices={requestChoices(destinations, 'tv', [])} value="gone" onChange={() => {}} />)
    expect(screen.getByLabelText<HTMLSelectElement>('New shows go to').value).toBe('tv')
  })

  it('falls back to the first library the profile sees when Seerr’s default is hidden', () => {
    const claires = requestChoices(destinations, 'tv', ['tv'])
    expect(claires.map((d) => d.id)).toEqual(['claire'])
    expect(requestFallback(claires)?.id).toBe('claire')
    expect(requestFallback(requestChoices(destinations, 'tv', []))?.id).toBe('tv')
    expect(requestFallback([])).toBeUndefined()
  })

  it('shows the first library when Seerr’s default is hidden, and saves it once picked', () => {
    const onChange = vi.fn()
    const choices = [
      { id: 'claire', name: 'Claire’s Shows', isDefault: false },
      { id: 'kids', name: 'Kids’ Shows', isDefault: false },
    ]
    render(<RequestLibrarySelect label="New shows go to" choices={choices} value={null} onChange={onChange} />)
    const select = screen.getByLabelText<HTMLSelectElement>('New shows go to')
    expect(select.value).toBe('claire')
    expect(select.options).toHaveLength(2)

    // Saved as a choice, so unhiding Seerr's default later doesn't move Claire's requests there.
    fireEvent.change(select, { target: { value: 'kids' } })
    fireEvent.change(select, { target: { value: 'claire' } })
    expect(onChange.mock.calls).toEqual([['kids'], ['claire']])
  })

  it('names the one library, labelled for screen readers', () => {
    render(<RequestLibraryOnly label="New shows go to" name="Claire’s Shows" />)
    expect(screen.getByRole('group', { name: 'New shows go to' })).toHaveTextContent('Claire’s Shows')
  })

  it('steers requests only when the profile is kept out of a library of the kind', () => {
    const libraries = [
      { id: 'tv', name: 'TV Shows', type: 'TvShows' as const },
      { id: 'rec', name: 'Recordings', type: 'TvShows' as const },
      { id: 'films', name: 'Movies', type: 'Movies' as const },
    ]
    expect(hidesLibraryOf(libraries, 'TvShows', ['tv'])).toBe(true)
    expect(hidesLibraryOf(libraries, 'TvShows', ['rec'])).toBe(false)
    expect(hidesLibraryOf(libraries, 'Movies', ['tv'])).toBe(false)
  })
})
