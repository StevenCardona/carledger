import type { MustMatchField } from '../models/cardReading'
import type { CardDifference } from '../models/newVehicle'

/** The differences of a `vehicle.card_mismatch` error; empty when the error has none. */
export function readCardDifferences(fields: unknown): CardDifference[] {
  if (!Array.isArray(fields)) {
    return []
  }
  const cardDifferences = fields.filter((field): field is CardDifference => {
    return typeof field === 'object' && field !== null && 'field' in field && 'cardValue' in field
  })
  return cardDifferences
}

/** The fields of a `vehicle.card_unreadable` error; empty when the error has none. */
export function readUnreadFields(fields: unknown): MustMatchField[] {
  if (!Array.isArray(fields)) {
    return []
  }
  const unreadFields = fields.filter((field): field is MustMatchField => {
    return typeof field === 'string'
  })
  return unreadFields
}
