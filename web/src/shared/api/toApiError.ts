import { AxiosError, AxiosHeaders } from 'axios'
import { ApiError } from './ApiError'

interface ProblemDetails {
  detail?: string
  code?: string
  fields?: unknown
}

/** Turns an axios error into `ApiError`: ProblemDetails `code` / `detail`, `Retry-After`, or status 0 without a response. */
export function toApiError(error: unknown): ApiError {
  if (error instanceof ApiError) {
    return error
  }
  if (!(error instanceof AxiosError) || error.response === undefined) {
    return new ApiError(0)
  }

  const { status, data, headers } = error.response
  const problem = readProblemDetails(data)
  const retryAfterSeconds = readRetryAfterSeconds(headers)

  return new ApiError(status, problem.detail, problem.code, retryAfterSeconds, problem.fields)
}

function readProblemDetails(data: unknown): ProblemDetails {
  try {
    const parsed: unknown = typeof data === 'string' ? JSON.parse(data) : data
    if (typeof parsed === 'object' && parsed !== null) {
      return parsed as ProblemDetails
    }
    return {}
  } catch {
    return {}
  }
}

function readRetryAfterSeconds(headers: unknown): number | undefined {
  const retryAfterHeader = AxiosHeaders.from(headers as AxiosHeaders).get('Retry-After')
  if (typeof retryAfterHeader !== 'string') {
    return undefined
  }
  const retryAfterSeconds = Number.parseInt(retryAfterHeader, 10)
  if (Number.isNaN(retryAfterSeconds)) {
    return undefined
  }
  return retryAfterSeconds
}
