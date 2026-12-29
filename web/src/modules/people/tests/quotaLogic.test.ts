import { describe, expect, it } from 'vitest'
import type { QuotaPeriod } from '@/shared/models/quotaPeriods'
import { applyDebtPayments } from '@/shared/utils/applyDebtPayments'
import { checkQuotaEntry } from '@/shared/utils/checkQuotaEntry'
import { describeQuotaDays } from '@/shared/utils/describeQuotaDays'
import { readWeekDay } from '@/shared/utils/parseWeekDays'
import { readQuotaEntryTypes } from '@/shared/utils/readQuotaEntryTypes'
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

  it('puts the days in week order although the API gives the newest first', () => {
    const periods = [buildPeriod('2026-06-03', 'Paid', 90000), buildPeriod('2026-06-01', 'Paid', 90000)]

    const [week] = groupPeriodsByWeek(periods)

    expect(
      week.periods.map((period) => {
        return period.dueDate
      }),
    ).toEqual(['2026-06-01', '2026-06-03'])
  })
})

describe('applyDebtPayments', () => {
  const periods = [
    buildPeriod('2026-06-04', 'PartlyPaid', 50000),
    buildPeriod('2026-06-03', 'NotPaid', 0),
    buildPeriod('2026-06-02', 'NotPaid', 0),
  ]

  function readOwed(balance: number, owedDates: string[]): number[] {
    return applyDebtPayments(periods, { balance, owedDates }).map((period) => {
      return period.owed
    })
  }

  it('covers the oldest quota first and leaves the rest as it was', () => {
    expect(readOwed(220000, ['2026-06-02', '2026-06-03', '2026-06-04'])).toEqual([40000, 90000, 90000])
    expect(readOwed(100000, ['2026-06-03', '2026-06-04'])).toEqual([40000, 60000, 0])
    expect(readOwed(0, [])).toEqual([0, 0, 0])
  })

  it('leaves the month as it is when the oldest quota owed is from before', () => {
    expect(readOwed(250000, ['2026-05-20', '2026-06-02', '2026-06-03', '2026-06-04'])).toEqual([40000, 90000, 90000])
  })
})

describe('readQuotaEntryTypes', () => {
  const quota = { balance: 90000, status: 'Active' as const }

  it('offers on a day only what can happen with it', () => {
    expect(readQuotaEntryTypes(quota, buildPeriod('2026-06-01', 'Paid', 90000))).toEqual([
      'NotPaid',
      'PartialPayment',
      'NotApplicable',
    ])
    expect(readQuotaEntryTypes(quota, buildPeriod('2026-06-02', 'NotPaid', 0))).toEqual(['DebtPayment', 'Forgiveness'])
    expect(readQuotaEntryTypes(quota, buildPeriod('2026-06-03', 'NotApplicable', 0))).toEqual([])
  })

  it('offers everything the quota allows without a day', () => {
    expect(readQuotaEntryTypes(quota, null)).toHaveLength(5)
    expect(readQuotaEntryTypes({ ...quota, balance: 0 }, null)).toEqual(['NotPaid', 'PartialPayment', 'NotApplicable'])
    expect(readQuotaEntryTypes({ ...quota, status: 'Ended' }, null)).toEqual(['DebtPayment', 'Forgiveness'])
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
