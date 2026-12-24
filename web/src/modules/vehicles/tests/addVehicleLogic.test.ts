import { describe, expect, it } from 'vitest'
import { vehicleFormSchema } from '../schemas/vehicleFormSchema'
import { getModalityOptions } from '../utils/getModalityOptions'
import { readCardDifferences, readUnreadFields } from '../utils/readCardErrorFields'
import { toNewVehicle } from '../utils/toNewVehicle'
import { toVehicleFormValues } from '../utils/toVehicleFormValues'
import { buildCardReading, vehicleCatalog } from './vehicleTestData'

function readErrorKeys(result: { success: boolean; error?: { issues: { message: string }[] } }): string[] {
  if (result.success || result.error === undefined) {
    return []
  }
  return result.error.issues.map((issue) => {
    return issue.message
  })
}

describe('toVehicleFormValues', () => {
  it('fills the form with what the card says, the suggested city and personal use for a private vehicle', () => {
    const formValues = toVehicleFormValues(buildCardReading())

    expect(formValues.plate).toBe('ABC123')
    expect(formValues.year).toBe('2019')
    expect(formValues.type).toBe('Car')
    expect(formValues.municipalityId).toBe('municipality-bogota')
    expect(formValues.modality).toBe('PersonalUse')
    expect(formValues.km).toBe('')
  })

  it('leaves the type and the modality to the user when the card allows two types and the service is public', () => {
    const cardReading = buildCardReading({
      typeOptions: [
        { code: 'Truck', name: 'Camión pequeño o mediano' },
        { code: 'DoubleAxleTruck', name: 'Camión doble troque' },
      ],
    })
    cardReading.fields.service = 'Public'

    const formValues = toVehicleFormValues(cardReading)

    expect(formValues.type).toBeNull()
    expect(formValues.modality).toBeNull()
  })

  it('leaves an unread field empty so the user can type it', () => {
    const cardReading = buildCardReading({ unreadFields: ['year'] })
    cardReading.fields.year = null

    const formValues = toVehicleFormValues(cardReading)

    expect(formValues.year).toBe('')
  })
})

describe('getModalityOptions', () => {
  it('offers the modalities of the card service that fit the chosen type', () => {
    const modalityOptions = getModalityOptions(vehicleCatalog, 'Private', 'Car')

    const codes = modalityOptions.map((modality) => {
      return modality.code
    })
    expect(codes).toEqual(['PersonalUse', 'RideHailing'])
  })

  it('offers nothing until the service and the type are known', () => {
    expect(getModalityOptions(vehicleCatalog, null, 'Car')).toEqual([])
    expect(getModalityOptions(vehicleCatalog, 'Private', null)).toEqual([])
  })
})

describe('vehicleFormSchema', () => {
  it('accepts the form of a read card once the km is typed', () => {
    const formValues = { ...toVehicleFormValues(buildCardReading()), km: '48320' }

    expect(vehicleFormSchema.safeParse(formValues).success).toBe(true)
  })

  it('asks for the km, the city, the type and the modality', () => {
    const formValues = {
      ...toVehicleFormValues(buildCardReading()),
      km: '',
      municipalityId: null,
      type: null,
      modality: null,
    }

    const errorKeys = readErrorKeys(vehicleFormSchema.safeParse(formValues))

    expect(errorKeys).toEqual(
      expect.arrayContaining(['kmRequired', 'municipalityRequired', 'typeRequired', 'modalityRequired']),
    )
  })

  it('refuses km above the API limit and numbers with letters', () => {
    const formValues = { ...toVehicleFormValues(buildCardReading()), km: '3000001', purchasePrice: '12 millones' }

    const errorKeys = readErrorKeys(vehicleFormSchema.safeParse(formValues))

    expect(errorKeys).toEqual(expect.arrayContaining(['kmTooHigh', 'wholeNumberInvalid']))
  })
})

describe('toNewVehicle', () => {
  it('sends numbers as numbers, empty optional fields as null and the answer to "is it in your name"', () => {
    const cardReading = buildCardReading()
    const formValues = { ...toVehicleFormValues(cardReading), km: ' 48320 ', purchasePrice: '' }

    const newVehicle = toNewVehicle(cardReading, formValues, vehicleCatalog, true)

    expect(newVehicle.cardReadingId).toBe('reading-1')
    expect(newVehicle.year).toBe(2019)
    expect(newVehicle.km).toBe(48320)
    expect(newVehicle.purchasePrice).toBeNull()
    expect(newVehicle.isInMyName).toBe(true)
    expect(newVehicle.modalityDetails).toBeNull()
  })

  it('keeps only the details the modality asks for', () => {
    const cardReading = buildCardReading()
    const formValues = {
      ...toVehicleFormValues(cardReading),
      km: '100',
      modality: 'RideHailing',
      platforms: 'Uber, DiDi ,',
      company: 'Taxis Libres',
    }

    const newVehicle = toNewVehicle(cardReading, formValues, vehicleCatalog, false)

    expect(newVehicle.modalityDetails?.platforms).toEqual(['Uber', 'DiDi'])
    expect(newVehicle.modalityDetails?.company).toBeNull()
  })
})

describe('readCardErrorFields', () => {
  it('reads the differences of a card_mismatch and the fields of a card_unreadable', () => {
    const differences = readCardDifferences([{ field: 'year', cardValue: '2019', formValue: '2018' }])
    const unreadFields = readUnreadFields(['plate', 'year'])

    expect(differences).toEqual([{ field: 'year', cardValue: '2019', formValue: '2018' }])
    expect(unreadFields).toEqual(['plate', 'year'])
  })

  it('returns nothing when the error has no fields', () => {
    expect(readCardDifferences(undefined)).toEqual([])
    expect(readUnreadFields(null)).toEqual([])
  })
})
