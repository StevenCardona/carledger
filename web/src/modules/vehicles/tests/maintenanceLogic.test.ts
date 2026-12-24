import { describe, expect, it } from 'vitest'
import type { MaintenancePlanItem } from '../models/maintenance'
import type { HistoryItem } from '../models/vehicleHistory'
import { createMaintenanceSchema } from '../schemas/maintenanceSchema'
import { checkPlanItemChange } from '../utils/checkPlanItemChange'
import { readPlanProgress } from '../utils/readPlanProgress'
import { summarizeMaintenance } from '../utils/summarizeMaintenance'
import { toNewMaintenance } from '../utils/toNewMaintenance'

function buildPlanItem(overrides: Partial<MaintenancePlanItem> = {}): MaintenancePlanItem {
  return {
    maintenanceTypeId: 'oil',
    code: 'oil_change',
    name: 'Cambio de aceite',
    intervalKm: 5000,
    intervalMonths: 6,
    isActive: true,
    isCustomized: false,
    lastDate: '2026-06-01',
    lastKm: 40000,
    lastSource: 'Record',
    dueKm: 45000,
    remainingKm: 300,
    dueDate: '2026-12-01',
    estimatedDate: '2026-07-12',
    nextDate: '2026-07-12',
    status: 'DueSoon',
    ...overrides,
  }
}

function buildRecord(date: string, amount: number, workshopName: string | null): HistoryItem {
  return {
    kind: 'Maintenance',
    id: `${date}-${amount}`,
    date,
    amount,
    fuelLog: null,
    expense: null,
    income: null,
    quotaEntry: null,
    maintenance: { km: null, items: [], workshopName },
  }
}

const baseValues = {
  typeIds: ['oil'],
  otherDescription: '',
  totalCost: '220000',
  km: '48320',
  date: '',
  workshopName: ' Taller Pérez ',
  partsCost: '',
  laborCost: '',
  durationHours: '1,5',
  isCorrective: false,
  note: '',
}

describe('readPlanProgress', () => {
  it('shows how much of the interval is used', () => {
    expect(readPlanProgress(buildPlanItem())).toBe(94)
    expect(readPlanProgress(buildPlanItem({ remainingKm: -200 }))).toBe(100)
    expect(readPlanProgress(buildPlanItem({ intervalKm: null }))).toBeNull()
  })
})

describe('maintenance form', () => {
  it('saves with what was done, the total and the km', () => {
    expect(createMaintenanceSchema([]).safeParse(baseValues).success).toBe(true)
    expect(toNewMaintenance(baseValues, [])).toMatchObject({
      items: [{ maintenanceTypeId: 'oil', otherDescription: null }],
      totalCost: 220000,
      km: 48320,
      workshopName: 'Taller Pérez',
      durationHours: 1.5,
    })
  })

  it('asks what "Otro" was', () => {
    const result = createMaintenanceSchema(['other']).safeParse({ ...baseValues, typeIds: ['other'] })

    expect(result.error?.issues[0].message).toBe('descriptionRequired')
  })
})

describe('checkPlanItemChange', () => {
  it('needs an interval to stay in the plan and accepts a last km of 0', () => {
    const values = { lastDoneDate: '2026-01-10', lastDoneKm: '0', intervalKm: '', intervalMonths: '', isActive: true }

    expect(checkPlanItemChange(values, '2026-06-01')).toBe('intervalRequired')
    expect(checkPlanItemChange({ ...values, intervalKm: '10000' }, '2026-06-01')).toBeNull()
    expect(checkPlanItemChange({ ...values, isActive: false }, '2026-06-01')).toBeNull()
    expect(checkPlanItemChange({ ...values, intervalMonths: '0' }, '2026-06-01')).toBe('numbersOnly')
  })
})

describe('summarizeMaintenance', () => {
  it('adds this year and finds the workshop with most visits', () => {
    const items = [
      buildRecord('2026-06-05', 142750, 'Taller Pérez'),
      buildRecord('2026-05-28', 350000, 'Taller Pérez'),
      buildRecord('2025-11-14', 220000, 'Lubricantes JM'),
    ]

    expect(summarizeMaintenance(items, 2026)).toEqual({
      spentThisYear: 492750,
      trustedWorkshop: { name: 'Taller Pérez', visits: 2 },
    })
  })
})
