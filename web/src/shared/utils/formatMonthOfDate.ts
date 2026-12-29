import { formatMonthYear } from './formatMonthYear'

/** The month of a business date, inside a sentence: `2023-06-14` → `junio 2023`. */
export function formatMonthOfDate(date: string): string {
  const [year, month] = date.split('-').map(Number)
  return formatMonthYear(year, month).toLowerCase()
}
