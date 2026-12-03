import type { RequestDestination } from '../../api/client'
import { requestFallback } from '../../lib/requestLibraries'

/**
 * Which library a kind of request goes to. The library it goes to without a choice (Seerr's default, or the first the
 * profile sees) stands for "not chosen" (null), so a profile that never chose follows Seerr if its default changes; a
 * choice that's since been hidden or gone shows as that library too.
 */
export function RequestLibrarySelect({
  choices,
  value,
  onChange,
  label,
}: {
  choices: Pick<RequestDestination, 'id' | 'name' | 'isDefault'>[]
  value: string | null | undefined
  onChange: (libraryId: string | null) => void
  label?: string
}) {
  const fallback = requestFallback(choices)
  const shown = choices.some((d) => d.id === value) ? value! : (fallback?.id ?? '')
  return (
    <select aria-label={label} value={shown} onChange={(e) => onChange(e.target.value === '' || e.target.value === fallback?.id ? null : e.target.value)}>
      {choices.map((d) => (
        <option key={d.id} value={d.id}>
          {d.name}
        </option>
      ))}
    </select>
  )
}
