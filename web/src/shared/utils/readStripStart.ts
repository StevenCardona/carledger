import type { QuotaFrequency } from '@/shared/models/personListItem'
import { addDays } from './addDays'

/** How far back the quota card looks: this week for a daily quota, the last few periods otherwise. */
export function readStripStart(frequency: QuotaFrequency, today: string): string {
  if (frequency === 'Daily') {
    return addDays(today, -6)
  }
  if (frequency === 'Weekly') {
    return addDays(today, -27)
  }
  if (frequency === 'Biweekly') {
    return addDays(today, -55)
  }
  return addDays(today, -95)
}
