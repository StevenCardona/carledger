import { describe, expect, it } from 'vitest'
import type { Obligation } from '../models/obligation'
import { createObligationPaymentSchema } from '../schemas/obligationPaymentSchema'
import { describeObligation } from '../utils/describeObligation'

const today = '2026-07-03'

function buildObligation(overrides: Partial<Obligation> = {}): Obligation {
  return {
    type: 'Soat',
    status: 'UpToDate',
    nextDueDate: '2026-08-28',
    lastPaidOn: null,
    lastPaidAmount: null,
    estimatedAnnualAmount: null,
    periodMonths: 12,
    isPayable: true,
    ruleId: 'co-soat',
    source: 'Ley 769 de 2002',
    sourceUrl: null,
    help: 'Seguro obligatorio.',
    ...overrides,
  }
}

describe('describeObligation', () => {
  it('counts the days left of a document about to expire and shows its last payment', () => {
    const obligation = buildObligation({ status: 'DueSoon', nextDueDate: '2026-07-15', lastPaidAmount: 620000 })

    const description = describeObligation(obligation, today)

    expect(description.when).toEqual({ kind: 'dueIn', days: 12, date: '2026-07-15' })
    expect(description.cost).toEqual({ kind: 'lastPaid', amount: 620000 })
  })

  it('says "sin datos" when neither a payment nor a verified amount exists', () => {
    const description = describeObligation(buildObligation(), today)

    expect(description.when).toEqual({ kind: 'until', date: '2026-08-28', days: 56 })
    expect(description.cost).toEqual({ kind: 'noData' })
  })

  it('uses the yearly estimate when there is one, and no date until the first payment', () => {
    const obligation = buildObligation({ nextDueDate: null, status: 'NoData', estimatedAnnualAmount: 1180000 })

    const description = describeObligation(obligation, today)

    expect(description.when).toEqual({ kind: 'noDate' })
    expect(description.cost).toEqual({ kind: 'estimated', amount: 1180000 })
  })

  it('treats a past due date as overdue', () => {
    const obligation = buildObligation({ status: 'Overdue', nextDueDate: '2026-06-01' })

    expect(describeObligation(obligation, today).when).toEqual({ kind: 'overdue', date: '2026-06-01' })
  })
})

describe('createObligationPaymentSchema', () => {
  it('asks for the validity only when the rule has no period', () => {
    const values = { amount: '620000', paidOn: '2026-07-01', validUntil: '' }

    const withPeriod = createObligationPaymentSchema(false).safeParse(values)
    const withoutPeriod = createObligationPaymentSchema(true).safeParse(values)

    expect(withPeriod.success).toBe(true)
    expect(withoutPeriod.error?.issues[0].message).toBe('validUntilRequired')
  })

  it('refuses an empty amount and a validity before the payment', () => {
    const result = createObligationPaymentSchema(false).safeParse({
      amount: '',
      paidOn: '2026-07-01',
      validUntil: '2026-06-01',
    })
    const messages = result.error?.issues.map((issue) => {
      return issue.message
    })

    expect(messages).toEqual(['amountRequired', 'validUntilBeforePaidOn'])
  })
})
