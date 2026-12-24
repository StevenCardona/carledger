export const weekDays = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'] as const

export type WeekDay = (typeof weekDays)[number]

/** The days of `applicableDays` (`"Monday, Tuesday"`), in week order. */
export function parseWeekDays(flags: string): WeekDay[] {
  const names = flags.split(',').map((name) => {
    return name.trim()
  })
  return weekDays.filter((weekDay) => {
    return names.includes(weekDay)
  })
}

/** The day of the week of a date (`yyyy-MM-dd`). */
export function readWeekDay(isoDate: string): WeekDay {
  const [year, month, day] = isoDate.split('-').map(Number)
  const sundayFirstIndex = new Date(Date.UTC(year, month - 1, day)).getUTCDay()
  const mondayFirstIndex = (sundayFirstIndex + 6) % 7
  return weekDays[mondayFirstIndex]
}
