/** Calendar days from one business date to another (negative when it already passed). */
export function countDays(fromDate: string, toDate: string): number {
  const millisecondsPerDay = 24 * 60 * 60 * 1000
  const fromTime = Date.parse(`${fromDate}T00:00:00Z`)
  const toTime = Date.parse(`${toDate}T00:00:00Z`)
  return Math.round((toTime - fromTime) / millisecondsPerDay)
}
