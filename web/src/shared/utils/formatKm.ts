const kmNumberFormat = new Intl.NumberFormat('es-CO', {
  maximumFractionDigits: 0,
  useGrouping: 'always',
})

/** Kilometres with Colombian grouping: `48.320 km`; a missing value shows `—`. */
export function formatKm(kilometres: number | null | undefined): string {
  if (kilometres === null || kilometres === undefined) {
    return '—'
  }
  const digits = kmNumberFormat.format(kilometres)
  return `${digits} km`
}
