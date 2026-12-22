const dayMonthFormat = new Intl.DateTimeFormat('es-CO', {
  day: 'numeric',
  month: 'short',
  timeZone: 'UTC',
})

/** A business date (`YYYY-MM-DD`) without the year, for lists grouped by month: `12 jun`. */
export function formatDayMonth(isoDate: string): string {
  const [year, month, day] = isoDate.split('-').map(Number)
  if (!year || !month || !day) {
    return isoDate
  }
  const calendarDay = new Date(Date.UTC(year, month - 1, day))
  const parts = dayMonthFormat.formatToParts(calendarDay)
  const dayText = readPart(parts, 'day')
  const monthText = readPart(parts, 'month').replace('.', '')
  return `${dayText} ${monthText}`
}

function readPart(parts: Intl.DateTimeFormatPart[], type: Intl.DateTimeFormatPartTypes): string {
  const part = parts.find((candidatePart) => {
    return candidatePart.type === type
  })
  return part?.value ?? ''
}
