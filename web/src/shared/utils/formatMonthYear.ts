const monthYearFormat = new Intl.DateTimeFormat('es-CO', {
  month: 'long',
  year: 'numeric',
  timeZone: 'UTC',
})

const shortMonthFormat = new Intl.DateTimeFormat('es-CO', {
  month: 'short',
  timeZone: 'UTC',
})

/** A calendar month as a title: `Junio 2026`. */
export function formatMonthYear(year: number, month: number): string {
  const firstDay = new Date(Date.UTC(year, month - 1, 1))
  const text = monthYearFormat.format(firstDay).replace(' de ', ' ')
  return text.charAt(0).toUpperCase() + text.slice(1)
}

/** A calendar month as a chart label: `Jun`. */
export function formatShortMonth(year: number, month: number): string {
  const firstDay = new Date(Date.UTC(year, month - 1, 1))
  const text = shortMonthFormat.format(firstDay).replace('.', '')
  return text.charAt(0).toUpperCase() + text.slice(1)
}
