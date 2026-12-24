import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaExceptionType } from '@/shared/models/quotaPeriods'

/** What is wrong with the amount of an exception before sending it (the API checks again); null when it is fine. */
export function checkQuotaEntry(
  type: QuotaExceptionType,
  amount: number | null,
  quota: Pick<FixedQuota, 'currentAmount' | 'balance'>,
): 'amountRequired' | 'partialTooHigh' | 'aboveDebt' | null {
  if (type === 'PartialPayment') {
    if (amount === null || amount <= 0) {
      return 'amountRequired'
    }
    if (amount >= quota.currentAmount) {
      return 'partialTooHigh'
    }
    return null
  }
  if (type === 'DebtPayment') {
    if (amount === null || amount <= 0) {
      return 'amountRequired'
    }
    if (amount > quota.balance) {
      return 'aboveDebt'
    }
    return null
  }
  if (type === 'Forgiveness' && amount !== null && amount > quota.balance) {
    return 'aboveDebt'
  }
  return null
}
