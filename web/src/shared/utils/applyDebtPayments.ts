import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaPeriod } from '@/shared/models/quotaPeriods'

/**
 * The quotas with what is owed of each one today. The API gives what was missing on the due date; debt payments and
 * forgiveness cover the oldest quota first, so only `owedDates` still owe and the oldest of them may owe just a part.
 */
export function applyDebtPayments(
  periods: QuotaPeriod[],
  quota: Pick<FixedQuota, 'balance' | 'owedDates'>,
): QuotaPeriod[] {
  const oldestOwedDate = quota.owedDates[0]
  const owedAfterOldest = periods
    .filter((period) => {
      return quota.owedDates.includes(period.dueDate) && period.dueDate !== oldestOwedDate
    })
    .reduce((sum, period) => {
      return sum + period.owed
    }, 0)

  return periods.map((period) => {
    if (period.dueDate === oldestOwedDate) {
      return { ...period, owed: quota.balance - owedAfterOldest }
    }
    if (!quota.owedDates.includes(period.dueDate)) {
      return { ...period, owed: 0 }
    }
    return period
  })
}
