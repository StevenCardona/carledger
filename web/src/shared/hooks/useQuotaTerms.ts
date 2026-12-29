import { useTranslations } from 'next-intl'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import { describeQuotaDays } from '@/shared/utils/describeQuotaDays'
import { formatCop } from '@/shared/utils/formatCop'

/** What was agreed, in words: "$60.000 diarios, lunes a sábado". */
export function useQuotaTerms(quota: FixedQuota): string {
  const t = useTranslations('quotas')
  const amountText = t(`every.${quota.frequency}`, { amount: formatCop(quota.currentAmount) })
  if (quota.frequency !== 'Daily') {
    return amountText
  }
  const days = describeQuotaDays(quota.applicableDays)
  if (days.kind !== 'list') {
    return `${amountText}, ${t(`days.${days.kind}`)}`
  }
  const dayNames = days.days.map((day) => {
    return t(`weekDayNames.${day}`)
  })
  return [amountText, ...dayNames].join(', ')
}
