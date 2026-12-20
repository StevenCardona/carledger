import { AxiosError, AxiosHeaders, type AxiosAdapter, type InternalAxiosRequestConfig } from 'axios'
import { afterEach, describe, expect, it } from 'vitest'
import { ApiError } from '@/shared/api/ApiError'
import { httpClient, setSessionTokenProvider } from '@/shared/api/httpClient'

interface FakeResponse {
  status: number
  body?: unknown
  headers?: Record<string, string>
}

/** Answers like the server would and records the request axios built. */
function fakeServer(fakeResponse: FakeResponse) {
  const requests: InternalAxiosRequestConfig[] = []
  const adapter: AxiosAdapter = async (config) => {
    requests.push(config)
    const response = {
      data: fakeResponse.body,
      status: fakeResponse.status,
      statusText: '',
      headers: new AxiosHeaders(fakeResponse.headers ?? {}),
      config,
      request: {},
    }
    if (fakeResponse.status >= 200 && fakeResponse.status < 300) {
      return response
    }
    throw new AxiosError('Request failed', AxiosError.ERR_BAD_RESPONSE, config, {}, response)
  }
  return { adapter, requests }
}

async function captureError(request: Promise<unknown>): Promise<ApiError> {
  try {
    await request
  } catch (caughtError) {
    if (caughtError instanceof ApiError) {
      return caughtError
    }
    throw caughtError
  }
  throw new Error('Expected the request to fail')
}

afterEach(() => {
  setSessionTokenProvider(async () => {
    return null
  })
})

describe('httpClient', () => {
  it('sends the Clerk session token as Bearer under /api and returns the data', async () => {
    setSessionTokenProvider(async () => {
      return 'session-token'
    })
    const server = fakeServer({ status: 200, body: JSON.stringify({ alertLeadDays: 15 }) })

    const profile = await httpClient.get<{ alertLeadDays: number }>('/profile', { adapter: server.adapter })

    expect(profile).toEqual({ alertLeadDays: 15 })
    const request = server.requests[0]
    expect(request.baseURL).toBe('/api')
    expect(request.url).toBe('/profile')
    expect(AxiosHeaders.from(request.headers).getAuthorization()).toBe('Bearer session-token')
  })

  it('sends no Authorization header without a session', async () => {
    const server = fakeServer({ status: 200, body: '' })

    await httpClient.get('/profile', { adapter: server.adapter })

    expect(AxiosHeaders.from(server.requests[0].headers).has('Authorization')).toBe(false)
  })

  it('sends JSON bodies as JSON and FormData as is', async () => {
    const server = fakeServer({ status: 200, body: '' })
    const formData = new FormData()
    formData.append('front', new Blob(['jpg']), 'card.jpg')

    await httpClient.put('/profile', { fullName: 'Ana', alertLeadDays: 10 }, { adapter: server.adapter })
    await httpClient.post('/profile/id-card', formData, { adapter: server.adapter })

    expect(server.requests[0].data).toBe('{"fullName":"Ana","alertLeadDays":10}')
    expect(server.requests[1].data).toBe(formData)
  })
})

describe('ApiError', () => {
  it('reads status, code and the Spanish detail from a ProblemDetails', async () => {
    const server = fakeServer({
      status: 404,
      body: JSON.stringify({ status: 404, detail: 'No encontramos ese vehículo.', code: 'vehicle.not_found' }),
    })

    const apiError = await captureError(httpClient.get('/vehicles/1', { adapter: server.adapter }))

    expect(apiError.status).toBe(404)
    expect(apiError.code).toBe('vehicle.not_found')
    expect(apiError.detail).toBe('No encontramos ese vehículo.')
  })

  it('has no code nor detail when the body has none (401)', async () => {
    const server = fakeServer({ status: 401, body: '' })

    const apiError = await captureError(httpClient.get('/profile', { adapter: server.adapter }))

    expect(apiError.status).toBe(401)
    expect(apiError.code).toBeUndefined()
    expect(apiError.detail).toBeUndefined()
  })

  it('reads Retry-After on 429', async () => {
    const server = fakeServer({
      status: 429,
      body: JSON.stringify({ detail: 'Vas muy rápido.', code: 'request.rate_limited' }),
      headers: { 'Retry-After': '42' },
    })

    const apiError = await captureError(httpClient.post('/profile/id-card', {}, { adapter: server.adapter }))

    expect(apiError.code).toBe('request.rate_limited')
    expect(apiError.retryAfterSeconds).toBe(42)
  })

  it('reports an unreachable server with status 0', async () => {
    const adapter: AxiosAdapter = async (config) => {
      throw new AxiosError('Network Error', AxiosError.ERR_NETWORK, config)
    }

    const apiError = await captureError(httpClient.get('/profile', { adapter }))

    expect(apiError.status).toBe(0)
  })
})
