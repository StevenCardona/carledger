import axios, { AxiosHeaders, type AxiosRequestConfig } from 'axios'
import { toApiError } from './toApiError'

/** Returns the Clerk session token, or null when there is no session. Set once by `ApiProvider`. */
export type SessionTokenProvider = () => Promise<string | null>

let sessionTokenProvider: SessionTokenProvider | undefined

/** Wires the Clerk session into every request (called by `providers/ApiProvider`). */
export function setSessionTokenProvider(provider: SessionTokenProvider): void {
  sessionTokenProvider = provider
}

/**
 * The only way the app talks to the API. Paths are relative to `/api` (the Next.js rewrites keep one origin).
 * Every request carries `Authorization: Bearer <Clerk session token>`; every failure becomes an `ApiError`.
 * A cancelled request (AbortSignal) rejects with axios' `CanceledError` (`axios.isCancel`).
 */
const axiosInstance = axios.create({
  baseURL: '/api',
})

axiosInstance.interceptors.request.use(async (config) => {
  if (sessionTokenProvider === undefined) {
    return config
  }
  const sessionToken = await sessionTokenProvider()
  if (sessionToken !== null) {
    const headers = AxiosHeaders.from(config.headers)
    headers.setAuthorization(`Bearer ${sessionToken}`)
    config.headers = headers
  }
  return config
})

axiosInstance.interceptors.response.use(
  (response) => {
    return response
  },
  (error: unknown) => {
    // A cancel (leaving the page) stays a cancel, so callers can tell it apart from a real failure.
    if (axios.isCancel(error)) {
      throw error
    }
    throw toApiError(error)
  },
)

export type HttpRequestConfig = Pick<AxiosRequestConfig, 'signal' | 'params' | 'adapter' | 'responseType'>

export const httpClient = {
  async get<TResponse>(url: string, config?: HttpRequestConfig): Promise<TResponse> {
    const response = await axiosInstance.get<TResponse>(url, config)
    return response.data
  },

  async post<TResponse>(url: string, body?: unknown, config?: HttpRequestConfig): Promise<TResponse> {
    const response = await axiosInstance.post<TResponse>(url, body, config)
    return response.data
  },

  async put<TResponse>(url: string, body?: unknown, config?: HttpRequestConfig): Promise<TResponse> {
    const response = await axiosInstance.put<TResponse>(url, body, config)
    return response.data
  },

  async patch<TResponse>(url: string, body?: unknown, config?: HttpRequestConfig): Promise<TResponse> {
    const response = await axiosInstance.patch<TResponse>(url, body, config)
    return response.data
  },

  async delete<TResponse>(url: string, config?: HttpRequestConfig): Promise<TResponse> {
    const response = await axiosInstance.delete<TResponse>(url, config)
    return response.data
  },
}
