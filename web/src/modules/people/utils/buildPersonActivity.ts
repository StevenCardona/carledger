import type { QuotaEvent, QuotaPeriod } from '@/shared/models/quotaPeriods'

export interface ActivityItem {
  key: string
  date: string
  /** `delivered`: a quota paid in full; the rest are the novedades. */
  kind: 'delivered' | QuotaEvent['type']
  /** Positive: what came in; negative: what is owed; null: nothing to show. */
  amount: number | null
  group: 'deliveries' | 'events'
}

/** "Lo que ha pasado con Carlos" (wireframe 07b): paid quotas and novedades, newest first. */
export function buildPersonActivity(periods: QuotaPeriod[], events: QuotaEvent[]): ActivityItem[] {
  const deliveries: ActivityItem[] = periods
    .filter((period) => {
      return period.state === 'Paid'
    })
    .map((period) => {
      return {
        key: `period-${period.dueDate}`,
        date: period.dueDate,
        kind: 'delivered',
        amount: period.paid,
        group: 'deliveries',
      }
    })
  const novedades: ActivityItem[] = events.map((event) => {
    return {
      key: `event-${event.id}`,
      date: event.date,
      kind: event.type,
      amount: readEventAmount(event),
      group: 'events',
    }
  })
  return [...deliveries, ...novedades].sort((first, second) => {
    return second.date.localeCompare(first.date)
  })
}

function readEventAmount(event: QuotaEvent): number | null {
  if (event.amount === null) {
    return null
  }
  if (event.type === 'DebtPayment' || event.type === 'PartialPayment') {
    return event.amount
  }
  return null
}
