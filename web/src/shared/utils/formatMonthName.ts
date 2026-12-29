import { formatMonthYear } from './formatMonthYear'

/** A month inside a sentence: `junio`. */
export function formatMonthName(year: number, month: number): string {
  const [name] = formatMonthYear(year, month).split(' ')
  return name.toLowerCase()
}
