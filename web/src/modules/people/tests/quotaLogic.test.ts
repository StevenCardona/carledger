import { describe, expect, it } from 'vitest'
import type { QuotaPeriod } from '@/shared/models/quotaPeriods'
import { checkQuotaEntry } from '@/shared/utils/checkQuotaEntry'
import { describeQuotaDays } from '@/shared/utils/describeQuotaDays'
import { readWeekDay } from '@/shared/utils/parseWeekDays'
import { buildPersonActivity } from '../utils/buildPersonActivity'
import { groupPeriodsByWeek } from '../utils/groupPeriodsByWeek'

function buildPeriod(dueDate: string, state: QuotaPeriod['state'], paid: number): QuotaPeriod {
  return { dueDate, number: 1, amount: 90000, paid, owed: state === 'NotApplicable' ? 0 : 90000 - paid, state }
}

describe('groupPeriodsByWeek', () => {
  it('groups Monday to Sunday and counts what was charged, met and owed', () => {
    const periods = [
      buildPeriod('2026-06-01', 'Paid', 90000),
      buildPeriod('2026-06-02', 'NotApplicable', 0),
      buildPeriod('2026-06-03', 'NotPaid', 0),
      buildPeriod('2026-06-08', 'Paid', 90000),
    ]

    const weeks = groupPeriodsByWeek(periods)

    expect(
      weeks.map((week) => {
        return [week.start, week.paid, week.dueCount, week.metCount, week.owed]
      }),
    ).toEqual([
      ['2026-06-01', 90000, 2, 1, 90000],
      ['2026-06-08', 90000, 1, 1, 0],
    ])
  })
})

describe('buildPersonActivity', () => {
  it('lists paid quotas and novedades, newest first', () => {
    const periods = [buildPeriod('2026-06-01', 'Paid', 90000), buildPeriod('2026-06-03', 'NotPaid', 0)]
    const events = [{ id: 'event-1', date: '2026-06-03', type: 'NotPaid' as const, amount: null, note: null }]

    const items = buildPersonActivity(periods, events)

    expect(
      items.map((item) => {
        return [item.date, item.kind, item.amount]
      }),
    ).toEqual([
      ['2026-06-03', 'NotPaid', null],
      ['2026-06-01', 'delivered', 90000],
    ])
  })
})

describe('quota helpers', () => {
  it('reads the day of the week and the usual days', () => {
    expect(readWeekDay('2026-06-01')).toBe('Monday')
    expect(describeQuotaDays('Monday, Tuesday, Wednesday, Thursday, Friday, Saturday').kind).toBe('mondayToSaturday')
    expect(describeQuotaDays('Monday, Wednesday').days).toEqual(['Monday', 'Wednesday'])
  })

  it('checks the amount of a partial payment and of a debt payment', () => {
    const quota = { currentAmount: 90000, balance: 180000 }

    expect(checkQuotaEntry('PartialPayment', 90000, quota)).toBe('partialTooHigh')
    expect(checkQuotaEntry('DebtPayment', 200000, quota)).toBe('aboveDebt')
    expect(checkQuotaEntry('NotPaid', null, quota)).toBeNull()
  })
})
