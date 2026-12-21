/**
 * A failed API call. Branch on `code` (api-reference §2); `detail` is the API's Spanish message, ready to show.
 * `status` 0 means the server could not be reached.
 */
export class ApiError extends Error {
  readonly status: number
  readonly code: string | undefined
  readonly detail: string | undefined
  readonly retryAfterSeconds: number | undefined
  /** Extra data of some errors (api-reference §2), e.g. the differences of `vehicle.card_mismatch`. */
  readonly fields: unknown

  constructor(status: number, detail?: string, code?: string, retryAfterSeconds?: number, fields?: unknown) {
    super(detail ?? `Request failed with status ${status}`)
    this.name = 'ApiError'
    this.status = status
    this.detail = detail
    this.code = code
    this.retryAfterSeconds = retryAfterSeconds
    this.fields = fields
  }
}
