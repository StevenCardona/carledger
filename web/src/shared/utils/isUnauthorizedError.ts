import { ApiError } from '@/shared/api/ApiError'

/** True when the API answered 401: the Clerk session is gone or no longer valid. */
export function isUnauthorizedError(error: unknown): boolean {
  if (!(error instanceof ApiError)) {
    return false
  }
  return error.status === 401
}
