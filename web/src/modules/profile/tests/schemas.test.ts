import { describe, expect, it } from 'vitest'
import { editNameSchema } from '../schemas/editNameSchema'
import { idCardReviewSchema } from '@/shared/schemas/idCardReviewSchema'
import { onboardingSchema } from '../schemas/onboardingSchema'

function readErrorKeys(result: { success: boolean; error?: { issues: { message: string }[] } }): string[] {
  if (result.success || result.error === undefined) {
    return []
  }
  return result.error.issues.map((issue) => {
    return issue.message
  })
}

describe('onboardingSchema', () => {
  it('accepts a name, one of the four lead-day options and the consent', () => {
    const result = onboardingSchema.safeParse({ fullName: '  Ana Gómez ', alertLeadDays: 10, hasAcceptedConsent: true })

    expect(result.success).toBe(true)
    expect(result.data?.fullName).toBe('Ana Gómez')
  })

  it('asks for the name and the consent', () => {
    const result = onboardingSchema.safeParse({ fullName: '   ', alertLeadDays: 15, hasAcceptedConsent: false })

    expect(readErrorKeys(result)).toEqual(['nameRequired', 'consentRequired'])
  })

  it('refuses lead days the API does not accept', () => {
    const result = onboardingSchema.safeParse({ fullName: 'Ana', alertLeadDays: 7, hasAcceptedConsent: true })

    expect(result.success).toBe(false)
  })
})

describe('editNameSchema', () => {
  it('refuses a name over 200 characters, as the API does', () => {
    const result = editNameSchema.safeParse({ fullName: 'a'.repeat(201) })

    expect(readErrorKeys(result)).toEqual(['nameTooLong'])
  })
})

describe('idCardReviewSchema', () => {
  it('requires only the document number', () => {
    const result = idCardReviewSchema.safeParse({ documentNumber: ' ', lastNames: '', firstNames: '', birthDate: '' })

    expect(readErrorKeys(result)).toEqual(['documentNumberRequired'])
  })

  it('sends blank fields as null and trims the rest', () => {
    const result = idCardReviewSchema.safeParse({
      documentNumber: ' 1020457788 ',
      lastNames: 'GÓMEZ PÉREZ',
      firstNames: '  ',
      birthDate: '12-MAR-1980',
    })

    expect(result.data).toEqual({
      documentNumber: '1020457788',
      lastNames: 'GÓMEZ PÉREZ',
      firstNames: null,
      birthDate: '12-MAR-1980',
    })
  })
})
