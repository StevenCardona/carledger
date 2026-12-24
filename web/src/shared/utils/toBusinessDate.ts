const bogotaDateFormat = new Intl.DateTimeFormat('en-CA', {
  timeZone: 'America/Bogota',
  year: 'numeric',
  month: '2-digit',
  day: '2-digit',
})

/** A UTC timestamp from the API (ISO 8601) as the Colombian calendar day it fell on: `YYYY-MM-DD`, ready for `formatDate`. */
export function toBusinessDate(utcTimestamp: string): string {
  const instant = new Date(utcTimestamp)
  return bogotaDateFormat.format(instant)
}
