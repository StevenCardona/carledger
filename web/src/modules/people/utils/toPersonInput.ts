import type { PersonDetail, PersonInput } from '../models/personDetail'
import type { PersonFormValues } from '../schemas/personFormSchema'

/** The API body from the form: empty texts become null and only chosen licence categories are sent. */
export function toPersonInput(values: PersonFormValues): PersonInput {
  const licenceCategories = values.licenceCategories
    .filter((licenceCategory) => {
      return licenceCategory.category !== ''
    })
    .map((licenceCategory) => {
      return {
        category: licenceCategory.category,
        expiryDate: licenceCategory.expiryDate === '' ? null : licenceCategory.expiryDate,
      }
    })
  return {
    fullName: values.fullName.trim(),
    documentType: values.documentType === '' ? null : values.documentType,
    documentNumber: toNullableText(values.documentNumber),
    phone: toNullableText(values.phone),
    role: values.role,
    licenceNumber: toNullableText(values.licenceNumber),
    licenceCategories,
    note: toNullableText(values.note),
  }
}

/** The form's starting values: empty for a new person, the saved data to edit one. */
export function toPersonFormValues(person: PersonDetail | null): PersonFormValues {
  if (person === null) {
    return {
      fullName: '',
      role: 'Driver',
      phone: '',
      documentType: '',
      documentNumber: '',
      licenceNumber: '',
      licenceCategories: [],
      note: '',
    }
  }
  return {
    fullName: person.fullName,
    role: person.role,
    phone: person.phone ?? '',
    documentType: person.documentType ?? '',
    documentNumber: person.documentNumber ?? '',
    licenceNumber: person.licenceNumber ?? '',
    licenceCategories: person.licenceCategories.map((licenceCategory) => {
      return { category: licenceCategory.category, expiryDate: licenceCategory.expiryDate ?? '' }
    }),
    note: person.note ?? '',
  }
}

function toNullableText(text: string): string | null {
  const trimmed = text.trim()
  if (trimmed === '') {
    return null
  }
  return trimmed
}
