import { useId } from 'react'
import type { RequestDestination } from '../../api/client'
import { requestFallback } from '../../lib/requestLibraries'

/**
 * Which library a kind of request goes to. Seerr's default library stands for "not chosen" (null), so a profile that
 * never chose follows Seerr if its default changes. With the default hidden from the profile, its requests go to the
 * first library it sees, which shows as chosen until another is; picking it saves it, so unhiding the default later
 * doesn't move them. A choice that's since been hidden or gone shows as where requests now go.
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
  const seerrs = choices.find((d) => d.isDefault)
  const fallback = requestFallback(choices)
  const shown = choices.some((d) => d.id === value) ? value! : (fallback?.id ?? '')
  return (
    <select aria-label={label} value={shown} onChange={(e) => onChange(e.target.value === '' || e.target.value === seerrs?.id ? null : e.target.value)}>
      {choices.map((d) => (
        <option key={d.id} value={d.id}>
          {d.name}
        </option>
      ))}
    </select>
  )
}

/** Where a kind of request goes when there's only one place: named, not chosen. */
export function RequestLibraryOnly({ label, name }: { label: string; name: string }) {
  const id = useId()
  return (
    <div className="profile-library" role="group" aria-labelledby={id}>
      <span id={id}>{label}</span>
      <span className="profile-library-only">{name}</span>
    </div>
  )
}
