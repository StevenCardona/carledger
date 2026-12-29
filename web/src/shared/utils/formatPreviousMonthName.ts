import { formatMonthName } from './formatMonthName'

/** The month before, inside a sentence: June 2026 → `mayo`. */
export function formatPreviousMonthName(year: number, month: number): string {
  if (month === 1) {
    return formatMonthName(year - 1, 12)
  }
  return formatMonthName(year, month - 1)
}
