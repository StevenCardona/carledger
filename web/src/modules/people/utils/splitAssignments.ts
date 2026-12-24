import type { PersonAssignment } from '../models/personDetail'

/** The person's vehicles now and before, each newest first. */
export function splitAssignments(assignments: PersonAssignment[]): {
  current: PersonAssignment[]
  past: PersonAssignment[]
} {
  const sorted = [...assignments].sort((first, second) => {
    return second.validFrom.localeCompare(first.validFrom)
  })
  const current = sorted.filter((assignment) => {
    return assignment.validTo === null
  })
  const past = sorted.filter((assignment) => {
    return assignment.validTo !== null
  })
  return { current, past }
}

/** The earliest assignment start: "contigo desde"; null without assignments. */
export function findFirstAssignmentDate(assignments: PersonAssignment[]): string | null {
  const dates = assignments
    .map((assignment) => {
      return assignment.validFrom
    })
    .sort()
  return dates[0] ?? null
}
