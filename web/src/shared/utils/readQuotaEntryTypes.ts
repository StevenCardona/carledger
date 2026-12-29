import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaExceptionType, QuotaPeriod } from '@/shared/models/quotaPeriods'

/** What can happen with the quota of a day; the rest are about the debt. */
export const quotaDayTypes: QuotaExceptionType[] = ['NotPaid', 'PartialPayment', 'NotApplicable']

const quotaDebtTypes: QuotaExceptionType[] = ['DebtPayment', 'Forgiveness']

/**
 * What can be recorded. On a day that counts as paid: what went differently; on one that is owed:
 * its payment. Nothing on a day that was not charged or whose debt is covered (the API takes one exception per quota).
 * Without a day: everything the quota allows.
 */
export function readQuotaEntryTypes(
  quota: Pick<FixedQuota, 'balance' | 'status'>,
  period: QuotaPeriod | null,
): QuotaExceptionType[] {
  if (period !== null) {
    if (period.state === 'Paid') {
      return quotaDayTypes
    }
    return period.owed > 0 ? quotaDebtTypes : []
  }
  const debtTypes = quota.balance > 0 ? quotaDebtTypes : []
  if (quota.status === 'Ended') {
    return debtTypes
  }
  return [...quotaDayTypes, ...debtTypes]
}
