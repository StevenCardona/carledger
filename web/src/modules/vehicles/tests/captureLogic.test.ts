import { describe, expect, it } from 'vitest'
import { ApiError } from '@/shared/api/ApiError'
import { vehicleCatalog } from './vehicleTestData'
import { fixedQuotaSchema } from '../schemas/fixedQuotaSchema'
import { fuelLogSchema } from '../schemas/fuelLogSchema'
import { parseQuantity } from '../utils/parseQuantity'
import { readFuelUnit, readFuelUnits } from '../utils/readFuelUnit'
import { readMovementWarnings } from '../utils/readMovementWarnings'
import { suggestQuota } from '../utils/suggestQuota'
import { toNewFixedQuota } from '../utils/toNewFixedQuota'

describe('parseQuantity', () => {
  it('reads a comma or a dot as decimals', () => {
    expect(parseQuantity('10,5')).toBe(10.5)
    expect(parseQuantity('8.25')).toBe(8.25)
  })

  it('rejects empty, zero and text', () => {
    expect(parseQuantity('')).toBeNull()
    expect(parseQuantity('0')).toBeNull()
    expect(parseQuantity('diez')).toBeNull()
  })
})

describe('readFuelUnit', () => {
  it('fills gas in m³, electricity in kWh and the rest in gallons', () => {
    expect(readFuelUnit('NaturalGas')).toBe('CubicMeter')
    expect(readFuelUnit('Electric')).toBe('KilowattHour')
    expect(readFuelUnit('Diesel')).toBe('Gallon')
    expect(readFuelUnits('GasolineNaturalGas')).toEqual(['Gallon', 'CubicMeter'])
  })
})

describe('fuelLogSchema', () => {
  it('saves with only amount, quantity and km (the defaults do the rest)', () => {
    const result = fuelLogSchema.safeParse({
      amount: '120000',
      quantity: '10',
      unit: 'Gallon',
      km: '48320',
      isFullTank: true,
      date: '',
      station: '',
      personId: '',
    })

    expect(result.success).toBe(true)
  })
})

describe('readMovementWarnings', () => {
  it('reads the soft warnings of movement.needs_confirmation', () => {
    const warnings = [{ code: 'fuel.price_out_of_range', detail: 'El precio por galón se ve raro.' }]
    const error = new ApiError(409, 'Revisa', 'movement.needs_confirmation', undefined, warnings)

    expect(readMovementWarnings(error)).toEqual(warnings)
  })

  it('returns null for any other error', () => {
    expect(readMovementWarnings(new ApiError(400, 'No', 'movement.invalid_km'))).toBeNull()
  })
})

describe('suggestQuota', () => {
  it('proposes a daily quota from the driver and rodamiento for public service', () => {
    const taxi = vehicleCatalog.modalities.find((modality) => {
      return modality.suggestsRodamiento
    })

    const kinds = suggestQuota(taxi).map((suggestion) => {
      return suggestion.kind
    })

    expect(kinds).toEqual(['driverQuota', 'rodamiento'])
  })
})

describe('toNewFixedQuota', () => {
  it('sends the days only for a daily quota, in week order', () => {
    const values = {
      direction: 'Incoming' as const,
      personId: 'person-1',
      counterpartyName: 'ignored',
      expenseConceptId: 'ignored',
      amount: '90000',
      frequency: 'Daily' as const,
      applicableDays: ['Wednesday', 'Monday'],
      startDate: '',
      endDate: '',
      totalQuotas: '',
    }

    expect(fixedQuotaSchema.safeParse(values).success).toBe(true)
    expect(toNewFixedQuota(values)).toEqual({
      direction: 'Incoming',
      personId: 'person-1',
      counterpartyName: null,
      expenseConceptId: null,
      amount: 90000,
      frequency: 'Daily',
      applicableDays: 'Monday, Wednesday',
      startDate: null,
      endDate: null,
      totalQuotas: null,
    })
  })

  it('asks who you pay and for what in an outgoing quota', () => {
    const result = fixedQuotaSchema.safeParse({
      direction: 'Outgoing',
      personId: '',
      counterpartyName: '',
      expenseConceptId: '',
      amount: '250000',
      frequency: 'Monthly',
      applicableDays: [],
      startDate: '',
      endDate: '',
      totalQuotas: '',
    })

    const messages = result.error?.issues.map((issue) => {
      return issue.message
    })
    expect(messages).toEqual(['counterpartyRequired', 'conceptRequired'])
  })
})
