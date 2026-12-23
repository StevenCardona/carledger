import { countDays } from '@/shared/utils/countDays'
import type { PersonListItem } from '@/shared/models/personListItem'

/** The one badge a person row shows, most important first: inactive, owes you, licence expired or about to. */
export type PersonBadge =
  | { kind: 'inactive' }
  | { kind: 'owes'; amount: number }
  | { kind: 'licenceExpired' }
  | { kind: 'licenceSoon'; days: number }
  | { kind: 'none' }

export function describePersonBadge(person: PersonListItem, today: string): PersonBadge {
  if (person.status === 'Inactive') {
    return { kind: 'inactive' }
  }
  if (person.quotaBalance > 0) {
    return { kind: 'owes', amount: person.quotaBalance }
  }
  if (person.licenceStatus === 'Overdue') {
    return { kind: 'licenceExpired' }
  }
  if (person.licenceStatus === 'DueSoon' && person.nextLicenceExpiry !== null) {
    return { kind: 'licenceSoon', days: Math.max(0, countDays(today, person.nextLicenceExpiry)) }
  }
  return { kind: 'none' }
}
