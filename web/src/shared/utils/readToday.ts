import { toBusinessDate } from './toBusinessDate'

/** Today in Bogotá as a business date (`YYYY-MM-DD`). Read it once per screen (`useState(readToday)`). */
export function readToday(): string {
  const now = new Date().toISOString()
  return toBusinessDate(now)
}
