export interface MonthOption {
  /** `yyyy-MM`, as the API takes it. */
  value: string
  year: number
  month: number
}

const monthOptionCount = 12

/** The month picker of Inicio: this month and the eleven before it, newest first. */
export function readMonthOptions(today: string): MonthOption[] {
  const [currentYear, currentMonth] = today.split('-').map(Number)
  const options: MonthOption[] = []
  for (let offset = 0; offset < monthOptionCount; offset++) {
    const monthIndex = currentYear * 12 + (currentMonth - 1) - offset
    const year = Math.floor(monthIndex / 12)
    const month = (monthIndex % 12) + 1
    const value = `${year}-${String(month).padStart(2, '0')}`
    options.push({ value, year, month })
  }
  return options
}
