import { describe, expect, it } from 'vitest'
import type { PersonListItem } from '@/shared/models/personListItem'
import type { PersonAssignment } from '../models/personDetail'
import { personFormSchema } from '../schemas/personFormSchema'
import { describePersonBadge } from '../utils/describePersonBadge'
import { maskDocumentNumber } from '../utils/maskDocumentNumber'
import { findFirstAssignmentDate, splitAssignments } from '../utils/splitAssignments'
import { toPersonFormValues, toPersonInput } from '../utils/toPersonInput'

const today = '2026-07-03'

function buildPerson(overrides: Partial<PersonListItem> = {}): PersonListItem {
  return {
    id: 'person-1',
    fullName: 'Carlos Ramírez',
    role: 'Driver',
    status: 'Active',
    isGenericClient: false,
    currentVehicles: [],
    licenceStatus: 'UpToDate',
    nextLicenceExpiry: '2027-08-14',
    currentQuota: null,
    quotaBalance: 0,
    ...overrides,
  }
}

function buildAssignment(overrides: Partial<PersonAssignment> = {}): PersonAssignment {
  return {
    assignmentId: 'assignment-1',
    vehicleId: 'vehicle-1',
    plate: 'ABC123',
    municipalityName: 'Cali',
    service: 'Private',
    makeName: 'Renault',
    lineName: 'Logan',
    coverPhotoId: null,
    role: 'MainDriver',
    validFrom: '2026-01-10',
    validTo: null,
    ...overrides,
  }
}

describe('describePersonBadge', () => {
  it('shows an inactive person as inactive before anything else', () => {
    const badge = describePersonBadge(buildPerson({ status: 'Inactive', quotaBalance: 90000 }), today)

    expect(badge).toEqual({ kind: 'inactive' })
  })

  it('shows what the person owes before the licence', () => {
    const badge = describePersonBadge(buildPerson({ quotaBalance: 90000, licenceStatus: 'Overdue' }), today)

    expect(badge).toEqual({ kind: 'owes', amount: 90000 })
  })

  it('counts the days until a licence that is about to expire', () => {
    const badge = describePersonBadge(buildPerson({ licenceStatus: 'DueSoon', nextLicenceExpiry: '2026-07-15' }), today)

    expect(badge).toEqual({ kind: 'licenceSoon', days: 12 })
  })

  it('shows nothing when everything is in order', () => {
    const badge = describePersonBadge(buildPerson(), today)

    expect(badge).toEqual({ kind: 'none' })
  })
})

describe('toPersonInput', () => {
  it('turns empty texts into null and keeps only chosen categories', () => {
    const values = {
      ...toPersonFormValues(null),
      fullName: '  Jorge Medina ',
      phone: ' ',
      licenceCategories: [
        { category: 'C1', expiryDate: '2027-08-14' },
        { category: 'B1', expiryDate: '' },
        { category: '', expiryDate: '2030-01-01' },
      ],
    }

    const input = toPersonInput(values)

    expect(input).toEqual({
      fullName: 'Jorge Medina',
      documentType: null,
      documentNumber: null,
      phone: null,
      role: 'Driver',
      licenceNumber: null,
      licenceCategories: [
        { category: 'C1', expiryDate: '2027-08-14' },
        { category: 'B1', expiryDate: null },
      ],
      note: null,
    })
  })

  it('requires the name', () => {
    const result = personFormSchema.safeParse(toPersonFormValues(null))

    expect(result.success).toBe(false)
    expect(result.error?.issues[0].message).toBe('personNameRequired')
  })
})

describe('splitAssignments', () => {
  it('separates current and past vehicles, newest first', () => {
    const old = buildAssignment({ assignmentId: 'old', validFrom: '2025-03-01', validTo: '2025-12-31' })
    const older = buildAssignment({ assignmentId: 'older', validFrom: '2024-01-01', validTo: '2024-06-30' })
    const current = buildAssignment({ assignmentId: 'current' })

    const result = splitAssignments([older, current, old])

    const readId = (assignment: PersonAssignment) => {
      return assignment.assignmentId
    }
    expect(result.current.map(readId)).toEqual(['current'])
    expect(result.past.map(readId)).toEqual(['old', 'older'])
    expect(findFirstAssignmentDate([current, older, old])).toBe('2024-01-01')
  })
})

describe('maskDocumentNumber', () => {
  it('shows only the last four digits', () => {
    expect(maskDocumentNumber('1032454050')).toBe('···· 4050')
  })
})
