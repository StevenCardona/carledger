import { countDays } from '@/shared/utils/countDays'
import type { Obligation } from '../models/obligation'

/** What the "when" line of a document card says; the view puts the texts. */
export type ObligationWhen =
  | { kind: 'noDate' }
  | { kind: 'overdue'; date: string }
  | { kind: 'dueIn'; days: number; date: string }
  | { kind: 'until'; date: string; days: number }

/** What the cost line says: the last payment, the yearly estimate with its source, or no data for the city. */
export type ObligationCost =
  { kind: 'lastPaid'; amount: number } | { kind: 'estimated'; amount: number } | { kind: 'noData' }

export interface ObligationDescription {
  when: ObligationWhen
  cost: ObligationCost
}

/** The two lines of a document card from its status, due date and amounts (pure: `today` is a business date). */
export function describeObligation(obligation: Obligation, today: string): ObligationDescription {
  return { when: describeWhen(obligation, today), cost: describeCost(obligation) }
}

function describeWhen(obligation: Obligation, today: string): ObligationWhen {
  const dueDate = obligation.nextDueDate
  if (dueDate === null) {
    return { kind: 'noDate' }
  }
  const days = countDays(today, dueDate)
  if (obligation.status === 'Overdue' || days < 0) {
    return { kind: 'overdue', date: dueDate }
  }
  if (obligation.status === 'DueSoon') {
    return { kind: 'dueIn', days, date: dueDate }
  }
  return { kind: 'until', date: dueDate, days }
}

function describeCost(obligation: Obligation): ObligationCost {
  if (obligation.lastPaidAmount !== null) {
    return { kind: 'lastPaid', amount: obligation.lastPaidAmount }
  }
  if (obligation.estimatedAnnualAmount !== null) {
    return { kind: 'estimated', amount: obligation.estimatedAnnualAmount }
  }
  return { kind: 'noData' }
}
