import type { ModalityDetails } from '../models/newVehicle'
import type { ModalityDetailName, ModalityEntry } from '../models/vehicleCatalog'

/** The modality details as typed in a form: lists are comma separated ("Uber, DiDi"). */
export type ModalityDetailTexts = Record<ModalityDetailName, string>

/** The details to send: only what the modality asks for; null when it asks for nothing. */
export function toModalityDetails(
  texts: ModalityDetailTexts,
  modality: ModalityEntry | undefined,
): ModalityDetails | null {
  if (modality === undefined || modality.extraData.length === 0) {
    return null
  }
  const asks = (detailName: ModalityDetailName) => {
    return modality.extraData.includes(detailName)
  }

  return {
    platforms: asks('platforms') ? toList(texts.platforms) : [],
    company: asks('company') ? toNullableText(texts.company) : null,
    internalNumber: asks('internalNumber') ? toNullableText(texts.internalNumber) : null,
    operationCardNumber: asks('operationCardNumber') ? toNullableText(texts.operationCardNumber) : null,
    route: asks('route') ? toNullableText(texts.route) : null,
    clients: asks('clients') ? toList(texts.clients) : [],
  }
}

/** The saved details back as form texts, to edit them. */
export function toModalityDetailTexts(details: ModalityDetails | null): ModalityDetailTexts {
  return {
    platforms: details?.platforms.join(', ') ?? '',
    company: details?.company ?? '',
    internalNumber: details?.internalNumber ?? '',
    operationCardNumber: details?.operationCardNumber ?? '',
    route: details?.route ?? '',
    clients: details?.clients.join(', ') ?? '',
  }
}

function toNullableText(text: string): string | null {
  const trimmed = text.trim()
  if (trimmed === '') {
    return null
  }
  return trimmed
}

function toList(text: string): string[] {
  const items = text
    .split(',')
    .map((item) => {
      return item.trim()
    })
    .filter((item) => {
      return item !== ''
    })
  return items
}
