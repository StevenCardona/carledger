import { describe, expect, it } from 'vitest'
import type { Assignment } from '../models/assignment'
import { describePastAssignments } from '../utils/describePastAssignments'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { formatMonthYear, formatShortMonth } from '@/shared/utils/formatMonthYear'
import type { VehicleDetail } from '../models/vehicleDetail'
import type { HistoryItem } from '../models/vehicleHistory'
import { odometerSchema } from '../schemas/odometerSchema'
import { describeHistoryItem } from '../utils/describeHistoryItem'
import { findMissingFacts } from '../utils/findMissingFacts'
import { groupHistoryByMonth } from '../utils/groupHistoryByMonth'
import { planPhotoChanges, type PhotoDraft } from '../utils/planPhotoChanges'
import { scaleTrendBars } from '@/shared/utils/scaleTrendBars'
import { splitOwnershipUsage } from '../utils/splitOwnershipUsage'
import { toCardReplacementFormValues } from '../utils/toCardReplacementFormValues'
import { toEditVehicleValues, toVehicleUpdate } from '../utils/toVehicleUpdate'
import { buildCardReading, vehicleCatalog } from './vehicleTestData'

function buildVehicle(overrides: Partial<VehicleDetail> = {}): VehicleDetail {
  return {
    id: 'vehicle-1',
    makeName: 'Toyota',
    lineName: 'Corolla',
    year: 2020,
    plate: 'ABC123',
    municipalityName: 'Bogotá D.C.',
    type: 'Car',
    service: 'Private',
    modality: 'RideHailing',
    modalityDetails: {
      platforms: ['Uber', 'DiDi'],
      company: null,
      internalNumber: null,
      operationCardNumber: null,
      route: null,
      clients: [],
    },
    currentKm: 48320,
    status: 'Active',
    isInUserName: true,
    coverPhotoId: null,
    photoIds: [],
    vehicleClass: 'AUTOMOVIL',
    fuel: 'Gasoline',
    displacementCc: 1800,
    color: 'Gris',
    registrationDate: null,
    purchaseDate: '2023-06-15',
    purchasePrice: 60000000,
    taxAppraisal: null,
    estimatedValue: 42000000,
    monthlyLegalCost: 96000,
    assignedPeople: [],
    ...overrides,
  }
}

function buildItem(overrides: Partial<HistoryItem>): HistoryItem {
  return {
    kind: 'Expense',
    id: 'item-1',
    date: '2026-06-12',
    amount: 120000,
    fuelLog: null,
    expense: null,
    income: null,
    quotaEntry: null,
    maintenance: null,
    ...overrides,
  }
}

function buildFile(name: string): File {
  return new File(['photo'], name, { type: 'image/jpeg' })
}

describe('describeHistoryItem', () => {
  it('shows a full tank as fuel going out, with its km and station', () => {
    const item = buildItem({
      kind: 'FuelLog',
      fuelLog: { km: 48320, isFullTank: true, station: 'Terpel Calle 100' },
    })

    const description = describeHistoryItem(item)

    expect(description.category).toBe('fuel')
    expect(description.direction).toBe('expense')
    expect(description.titleKey).toBe('fuelFull')
    expect(description.km).toBe(48320)
    expect(description.details).toEqual(['Terpel Calle 100'])
  })

  it('puts a document expense under documents and leaves out empty details', () => {
    const item = buildItem({
      expense: {
        conceptName: 'SOAT',
        categoryCode: 'documents_and_taxes',
        km: null,
        provider: 'Seguros del Estado',
        description: '  ',
      },
    })

    const description = describeHistoryItem(item)

    expect(description.category).toBe('legal')
    expect(description.titleValues).toEqual({ concept: 'SOAT' })
    expect(description.details).toEqual(['Seguros del Estado'])
  })

  it('counts an incoming debt payment as income and a not paid day as no money moved', () => {
    const debtPayment = buildItem({
      kind: 'QuotaEntry',
      quotaEntry: { direction: 'Incoming', type: 'DebtPayment', personName: 'Carlos', counterpartyName: null },
    })
    const notPaid = buildItem({
      kind: 'QuotaEntry',
      quotaEntry: { direction: 'Incoming', type: 'NotPaid', personName: 'Carlos', counterpartyName: null },
    })

    expect(describeHistoryItem(debtPayment).direction).toBe('income')
    expect(describeHistoryItem(notPaid).direction).toBe('none')
    expect(describeHistoryItem(notPaid).titleKey).toBe('quotaNotPaid')
  })

  it('names a maintenance by its items, the free text one by what the user wrote', () => {
    const item = buildItem({
      kind: 'Maintenance',
      maintenance: {
        km: 47000,
        items: [
          { name: 'Alineación', otherDescription: null },
          { name: 'Otro', otherDescription: 'Balanceo' },
        ],
        workshopName: 'Taller Pérez',
      },
    })

    const description = describeHistoryItem(item)

    expect(description.category).toBe('maintenance')
    expect(description.titleValues).toEqual({ names: 'Alineación, Balanceo' })
  })
})

describe('groupHistoryByMonth', () => {
  it('groups newest first under each month with the totals the API sent', () => {
    const items = [
      buildItem({ id: 'a', date: '2026-06-12' }),
      buildItem({ id: 'b', date: '2026-06-03' }),
      buildItem({ id: 'c', date: '2026-05-28' }),
    ]
    const months = [
      { year: 2026, month: 6, spent: 482750, received: 1732750 },
      { year: 2026, month: 5, spent: 1110000, received: 1650000 },
    ]

    const groups = groupHistoryByMonth(items, months)

    const groupMonths = groups.map((group) => {
      return group.month
    })
    const juneIds = groups[0].items.map((item) => {
      return item.id
    })
    expect(groupMonths).toEqual([6, 5])
    expect(juneIds).toEqual(['a', 'b'])
    expect(groups[1].spent).toBe(1110000)
  })
})

describe('planPhotoChanges', () => {
  it('removes what was taken out, uploads the new ones and points the cover at a new file', () => {
    const newFile = buildFile('new.jpg')
    const drafts: PhotoDraft[] = [
      { kind: 'saved', photoId: 'photo-2' },
      { kind: 'new', file: newFile, previewUrl: 'blob:1' },
    ]

    const photoChanges = planPhotoChanges(['photo-1', 'photo-2'], 'photo-1', drafts, 1)

    expect(photoChanges.removedPhotoIds).toEqual(['photo-1'])
    expect(photoChanges.newFiles).toEqual([newFile])
    expect(photoChanges.cover).toEqual({ kind: 'new', newFileIndex: 0 })
  })

  it('sends no cover when it stays the same', () => {
    const drafts: PhotoDraft[] = [{ kind: 'saved', photoId: 'photo-1' }]

    const photoChanges = planPhotoChanges(['photo-1'], 'photo-1', drafts, 0)

    expect(photoChanges.cover).toBeNull()
    expect(photoChanges.removedPhotoIds).toEqual([])
  })
})

describe('scaleTrendBars', () => {
  it('scales every bar to the largest amount and keeps empty months at zero', () => {
    const bars = scaleTrendBars([
      { year: 2026, month: 5, received: 1000000, spent: 500000 },
      { year: 2026, month: 6, received: 0, spent: 250000 },
    ])

    expect(bars[0].receivedHeight).toBe(100)
    expect(bars[0].spentHeight).toBe(50)
    expect(bars[1].receivedHeight).toBe(0)
    expect(bars[1].spentHeight).toBe(25)
  })
})

describe('findMissingFacts', () => {
  it('lists the empty editable facts, appraisal first', () => {
    const vehicle = buildVehicle({ purchasePrice: null })

    expect(findMissingFacts(vehicle)).toEqual(['taxAppraisal', 'purchasePrice'])
  })
})

describe('splitOwnershipUsage', () => {
  it('gives whole percentages that add up to 100', () => {
    const split = splitOwnershipUsage(96000, 520000)

    expect(split?.ownershipPercent).toBe(16)
    expect(split?.usagePercent).toBe(84)
  })

  it('is null when neither cost is known', () => {
    expect(splitOwnershipUsage(null, null)).toBeNull()
  })
})

describe('toVehicleUpdate', () => {
  it('sends only the purchase and appraisal when the modality stays the same', () => {
    const vehicle = buildVehicle()
    const values = { ...toEditVehicleValues(vehicle), taxAppraisal: '45000000' }

    const update = toVehicleUpdate(values, vehicle, vehicleCatalog)

    expect(update.modalityChange).toBeNull()
    expect(update.changes).toEqual({ purchaseDate: '2023-06-15', purchasePrice: 60000000, taxAppraisal: 45000000 })
  })

  it('opens a new modality period from the chosen date, without the details it does not ask for', () => {
    const vehicle = buildVehicle()
    const values = { ...toEditVehicleValues(vehicle), modality: 'PersonalUse', since: '2026-06-01' }

    const update = toVehicleUpdate(values, vehicle, vehicleCatalog)

    expect(update.modalityChange).toEqual({ modality: 'PersonalUse', modalityDetails: null, validFrom: '2026-06-01' })
  })

  it('treats new platforms as a modality change', () => {
    const vehicle = buildVehicle()
    const values = { ...toEditVehicleValues(vehicle), platforms: 'Uber, DiDi, Cabify' }

    const update = toVehicleUpdate(values, vehicle, vehicleCatalog)

    expect(update.modalityChange?.modalityDetails?.platforms).toEqual(['Uber', 'DiDi', 'Cabify'])
    expect(update.modalityChange?.validFrom).toBeNull()
  })
})

describe('toCardReplacementFormValues', () => {
  it('keeps the vehicle type, modality, details and km when the new card still fits them', () => {
    const vehicle = buildVehicle()

    const formValues = toCardReplacementFormValues(buildCardReading(), vehicle)

    expect(formValues.type).toBe('Car')
    expect(formValues.modality).toBe('RideHailing')
    expect(formValues.platforms).toBe('Uber, DiDi')
    expect(formValues.km).toBe('48320')
    expect(formValues.plate).toBe('ABC123')
  })

  it('lets the user choose again when the card changed the service', () => {
    const vehicle = buildVehicle()
    const cardReading = buildCardReading()
    cardReading.fields.service = 'Public'

    const formValues = toCardReplacementFormValues(cardReading, vehicle)

    expect(formValues.modality).toBeNull()
    expect(formValues.platforms).toBe('')
  })
})

describe('odometerSchema', () => {
  it('asks for a reason only when it is a correction', () => {
    const plain = odometerSchema.safeParse({ km: '48500', isCorrection: false, reason: '' })
    const correction = odometerSchema.safeParse({ km: '1200', isCorrection: true, reason: '' })

    expect(plain.success).toBe(true)
    expect(correction.success).toBe(false)
    expect(correction.error?.issues[0].message).toBe('reasonRequired')
  })

  it('refuses a km that is not a number', () => {
    const result = odometerSchema.safeParse({ km: '48.500 km', isCorrection: false, reason: '' })

    expect(result.error?.issues[0].message).toBe('kmRequired')
  })
})

describe('month and day formats', () => {
  it('writes months and days as the wireframes do', () => {
    expect(formatMonthYear(2026, 6)).toBe('Junio 2026')
    expect(formatShortMonth(2026, 6)).toBe('Jun')
    expect(formatDayMonth('2026-06-12')).toBe('12 jun')
  })
})

describe('describePastAssignments', () => {
  it('lists only ended assignments with their months, newest first as the API sends them', () => {
    const base: Assignment = {
      id: 'current',
      vehicleId: 'vehicle-1',
      plate: 'ABC123',
      personId: 'person-1',
      personName: 'Carlos Ramírez',
      role: 'MainDriver',
      validFrom: '2026-01-10',
      validTo: null,
      warnings: [],
    }
    const ended: Assignment = {
      ...base,
      id: 'ended',
      personName: 'Andrés Gil',
      validFrom: '2025-03-01',
      validTo: '2025-12-31',
    }

    const periods = describePastAssignments([base, ended])

    expect(periods).toEqual([{ assignmentId: 'ended', name: 'Andrés Gil', from: 'marzo 2025', to: 'diciembre 2025' }])
  })
})
