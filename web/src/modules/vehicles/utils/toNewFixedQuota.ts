import { weekDays } from '@/shared/utils/parseWeekDays'
import type { NewFixedQuota } from '../models/newFixedQuota'
import type { FixedQuotaValues } from '../schemas/fixedQuotaSchema'

/** The API body from the form: an incoming quota has no counterparty or concept; days only for daily quotas. */
export function toNewFixedQuota(values: FixedQuotaValues): NewFixedQuota {
  const isIncoming = values.direction === 'Incoming'
  const days = weekDays.filter((weekDay) => {
    return values.applicableDays.includes(weekDay)
  })
  return {
    direction: values.direction,
    personId: values.personId === '' ? null : values.personId,
    counterpartyName: isIncoming || values.counterpartyName.trim() === '' ? null : values.counterpartyName.trim(),
    expenseConceptId: isIncoming || values.expenseConceptId === '' ? null : values.expenseConceptId,
    amount: Number(values.amount),
    frequency: values.frequency,
    applicableDays: values.frequency === 'Daily' ? days.join(', ') : null,
    startDate: values.startDate === '' ? null : values.startDate,
    endDate: values.endDate === '' ? null : values.endDate,
    totalQuotas: values.totalQuotas === '' ? null : Number(values.totalQuotas),
  }
}
