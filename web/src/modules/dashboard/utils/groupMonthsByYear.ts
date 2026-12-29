import type { MonthOption } from './readMonthOptions'

export interface YearMonths {
  year: number
  months: MonthOption[]
}

/** The months of the picker as a calendar reads: oldest year first and, inside it, January to December. */
export function groupMonthsByYear(options: MonthOption[]): YearMonths[] {
  const years: YearMonths[] = []
  const oldestFirst = [...options].reverse()
  for (const option of oldestFirst) {
    const lastYear = years.at(-1)
    if (lastYear !== undefined && lastYear.year === option.year) {
      lastYear.months.push(option)
    } else {
      years.push({ year: option.year, months: [option] })
    }
  }
  return years
}
