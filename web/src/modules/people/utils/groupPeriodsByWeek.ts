import type { QuotaPeriod } from '@/shared/models/quotaPeriods'
import { addDays } from '@/shared/utils/addDays'
import { readWeekDay, weekDays } from '@/shared/utils/parseWeekDays'

export interface DeliveryWeek {
  /** Monday of the week. */
  start: string
  periods: QuotaPeriod[]
  paid: number
  /** Quotas that were charged (not "No aplica" or paused). */
  dueCount: number
  metCount: number
  owed: number
}

/** "Entregas de junio" (wireframe 07b): the quotas week by week, Monday to Sunday, oldest first (the API gives them newest first). */
export function groupPeriodsByWeek(periods: QuotaPeriod[]): DeliveryWeek[] {
  const weeks: DeliveryWeek[] = []
  const oldestFirst = [...periods].sort((first, second) => {
    return first.dueDate.localeCompare(second.dueDate)
  })
  for (const period of oldestFirst) {
    const dayIndex = weekDays.indexOf(readWeekDay(period.dueDate))
    const start = addDays(period.dueDate, -dayIndex)
    let week = weeks.find((candidateWeek) => {
      return candidateWeek.start === start
    })
    if (week === undefined) {
      week = { start, periods: [], paid: 0, dueCount: 0, metCount: 0, owed: 0 }
      weeks.push(week)
    }
    week.periods.push(period)
    week.paid += period.paid
    week.owed += period.owed
    if (period.state !== 'NotApplicable' && period.state !== 'Paused') {
      week.dueCount += 1
    }
    if (period.state === 'Paid') {
      week.metCount += 1
    }
  }
  return weeks
}
