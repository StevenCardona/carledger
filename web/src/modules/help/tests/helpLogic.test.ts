import { describe, expect, it } from 'vitest'
import type { ObligationHelp } from '../models/obligationHelp'
import { groupObligationHelp } from '../utils/groupObligationHelp'

function buildRule(
  ruleId: string,
  type: ObligationHelp['type'],
  jurisdictionLevel: ObligationHelp['jurisdictionLevel'],
  jurisdictionName: string | null,
): ObligationHelp {
  return {
    ruleId,
    type,
    jurisdictionLevel,
    jurisdictionName,
    appliesTo: null,
    help: `${ruleId} help`,
    source: 'Ley',
    sourceUrl: null,
  }
}

describe('groupObligationHelp', () => {
  it('keeps one entry per document in the API order, national rule first', () => {
    const groups = groupObligationHelp([
      buildRule('soat', 'Soat', 'National', null),
      buildRule('tax-cundinamarca', 'VehicleTax', 'Department', 'Cundinamarca'),
      buildRule('tax-antioquia', 'VehicleTax', 'Department', 'Antioquia'),
      buildRule('tax-bogota', 'VehicleTax', 'Municipality', 'Bogotá D.C.'),
      buildRule('tax-national', 'VehicleTax', 'National', null),
    ])

    expect(
      groups.map((group) => {
        return group.type
      }),
    ).toEqual(['Soat', 'VehicleTax'])
    expect(
      groups[1].rules.map((rule) => {
        return rule.ruleId
      }),
    ).toEqual(['tax-national', 'tax-antioquia', 'tax-cundinamarca', 'tax-bogota'])
  })
})
