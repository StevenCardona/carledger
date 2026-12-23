import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import type { Assignment } from '../models/assignment'

export interface PastAssignmentPeriod {
  assignmentId: string
  name: string
  /** "marzo 2025". */
  from: string
  to: string
}

const shownPastCount = 3

/** The last few people who drove the vehicle and when, for "Antes: …"; empty when nobody did. */
export function describePastAssignments(history: Assignment[]): PastAssignmentPeriod[] {
  const ended = history.filter((assignment) => {
    return assignment.validTo !== null
  })
  return ended.slice(0, shownPastCount).map((assignment) => {
    return {
      assignmentId: assignment.id,
      name: assignment.personName,
      from: readMonth(assignment.validFrom),
      to: readMonth(assignment.validTo ?? assignment.validFrom),
    }
  })
}

function readMonth(date: string): string {
  const [year, month] = date.split('-').map(Number)
  return formatMonthYear(year, month).toLowerCase()
}
