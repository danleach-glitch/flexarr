import { fireEvent, render, screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import type { RequestDestination } from '../../api/client'
import { hasRequestChoice, requestChoices, requestFallback } from '../../lib/requestLibraries'
import { RequestLibrarySelect } from './RequestLibrarySelect'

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

  it('treats the first library as no choice when Seerr’s default is hidden', () => {
    const onChange = vi.fn()
    const choices = [
      { id: 'claire', name: 'Claire’s Shows', isDefault: false },
      { id: 'kids', name: 'Kids’ Shows', isDefault: false },
    ]
    render(<RequestLibrarySelect label="New shows go to" choices={choices} value={null} onChange={onChange} />)
    const select = screen.getByLabelText<HTMLSelectElement>('New shows go to')
    expect(select.value).toBe('claire')
    expect(select.options).toHaveLength(2)

    fireEvent.change(select, { target: { value: 'kids' } })
    fireEvent.change(select, { target: { value: 'claire' } })
    expect(onChange.mock.calls).toEqual([['kids'], [null]])
  })
})
