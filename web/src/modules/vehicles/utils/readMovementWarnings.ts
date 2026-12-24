import { ApiError } from '@/shared/api/ApiError'
import type { MovementWarning } from '../models/movement'

const needsConfirmationCode = 'movement.needs_confirmation'

/** The soft warnings of a `409 movement.needs_confirmation`; null for any other error. */
export function readMovementWarnings(error: unknown): MovementWarning[] | null {
  if (!(error instanceof ApiError) || error.code !== needsConfirmationCode || !Array.isArray(error.fields)) {
    return null
  }
  return error.fields.filter((field): field is MovementWarning => {
    return typeof field === 'object' && field !== null && 'code' in field && 'detail' in field
  })
}
