import { parseWeekDays, weekDays, type WeekDay } from './parseWeekDays'

/** How to say the days of a daily quota: every day, Monday to Saturday, or the list (`"Monday, Wednesday"`). */
export function describeQuotaDays(flags: string): { kind: 'everyDay' | 'mondayToSaturday' | 'list'; days: WeekDay[] } {
  const days = parseWeekDays(flags)
  if (days.length === weekDays.length) {
    return { kind: 'everyDay', days }
  }
  const mondayToSaturday: WeekDay[] = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday']
  const isMondayToSaturday =
    days.length === mondayToSaturday.length &&
    mondayToSaturday.every((day) => {
      return days.includes(day)
    })
  if (isMondayToSaturday) {
    return { kind: 'mondayToSaturday', days }
  }
  return { kind: 'list', days }
}
