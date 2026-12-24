const dateFormat = new Intl.DateTimeFormat('es-CO', {
  day: 'numeric',
  month: 'short',
  year: 'numeric',
  timeZone: 'UTC',
})

/**
 * A business date from the API (`YYYY-MM-DD`, America/Bogota) as the wireframes show it: `10 ene 2026`.
 * The date is read as a calendar day, so no time zone can move it to the day before.
 */
export function formatDate(isoDate: string): string {
  const [year, month, day] = isoDate.split('-').map(Number)
  if (!year || !month || !day) {
    return isoDate
  }
  const calendarDay = new Date(Date.UTC(year, month - 1, day))
  const parts = dateFormat.formatToParts(calendarDay)
  const dayText = readPart(parts, 'day')
  const monthText = readPart(parts, 'month').replace('.', '')
  const yearText = readPart(parts, 'year')
  return `${dayText} ${monthText} ${yearText}`
}

function readPart(parts: Intl.DateTimeFormatPart[], type: Intl.DateTimeFormatPartTypes): string {
  const part = parts.find((candidatePart) => {
    return candidatePart.type === type
  })
  return part?.value ?? ''
}
