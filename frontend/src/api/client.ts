import { sessionFrom, sessionStore } from '../auth/session'
import { activityStore } from './activity'
import type { ApiResponse, AuthResponse } from './types'

// Thrown for every failed call. `errors` holds the backend's validation
// errors by field name, e.g. { Password: ["The field Password must ..."] }.
export class ApiError extends Error {
  readonly status: number
  readonly errors: Record<string, string[]>

  constructor(message: string, status: number, errors?: Record<string, string[]>) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.errors = errors ?? {}
  }
}

export interface ApiResult<T> {
  data: T
  message: string
}

type Method = 'GET' | 'POST' | 'PUT' | 'DELETE'

// Some failures come without our JSON body (for example 401/403 from the JWT
// middleware, or a proxy error when the API is down), so they get a default text.
const defaultMessages: Record<number, string> = {
  0: 'Cannot reach the server. Is the API running?',
  401: 'Your session has expired. Please log in again.',
  403: 'You do not have permission to do this.',
  404: 'Not found.',
  500: 'The API is not reachable or failed. Is the backend running?',
  502: 'The API is not reachable. Is the backend running?',
  503: 'The API is not reachable. Is the backend running?',
  504: 'The API is not reachable. Is the backend running?',
}

// These endpoints are how you get a token, so they never send one
// and a 401 from them must not start a token refresh.
const PUBLIC_AUTH_PATHS = ['/api/auth/login', '/api/auth/register', '/api/auth/refresh']

interface Attempt<T> {
  status: number
  payload: ApiResponse<T> | null
  sentToken: boolean
}

async function send<T>(method: Method, path: string, body: unknown): Promise<Attempt<T>> {
  const session = PUBLIC_AUTH_PATHS.includes(path) ? null : sessionStore.get()
  const headers: Record<string, string> = { Accept: 'application/json' }
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  if (session) headers.Authorization = `Bearer ${session.token}`

  const started = performance.now()
  let response: Response
  try {
    response = await fetch(path, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
    })
  } catch {
    activityStore.add({ method, path, status: 0, durationMs: 0, message: defaultMessages[0] })
    throw new ApiError(defaultMessages[0], 0)
  }

  const text = await response.text()
  let payload: ApiResponse<T> | null = null
  if (text) {
    try {
      payload = JSON.parse(text) as ApiResponse<T>
    } catch {
      // Not JSON (e.g. an HTML error page from a proxy): keep payload null.
    }
  }

  activityStore.add({
    method,
    path,
    status: response.status,
    durationMs: Math.round(performance.now() - started),
    message: payload?.message ?? (response.statusText || defaultMessages[response.status] || ''),
  })

  return { status: response.status, payload, sentToken: session !== null }
}

// Only one refresh at a time: if three calls get 401 together,
// they all wait for the same POST /api/auth/refresh.
let refreshInFlight: Promise<boolean> | null = null

// Trades the refresh token for a new pair of tokens.
// Returns false (and logs the user out) when the backend refuses.
export function refreshSession(): Promise<boolean> {
  const session = sessionStore.get()
  if (!session) return Promise.resolve(false)

  refreshInFlight ??= (async () => {
    try {
      const { status, payload } = await send<AuthResponse>('POST', '/api/auth/refresh', {
        token: session.token,
        refreshToken: session.refreshToken,
      })
      if (status === 200 && payload?.data) {
        sessionStore.set(sessionFrom(payload.data))
        return true
      }
      if (status === 401 || status === 400) sessionStore.set(null)
      return false
    } catch {
      return false
    } finally {
      refreshInFlight = null
    }
  })()

  return refreshInFlight
}

export async function apiRequest<T>(method: Method, path: string, body?: unknown): Promise<ApiResult<T>> {
  let attempt = await send<T>(method, path, body)

  // The access token expired: get a new one with the refresh token, then retry once.
  if (attempt.status === 401 && attempt.sentToken) {
    if (await refreshSession()) {
      attempt = await send<T>(method, path, body)
    }
    if (attempt.status === 401) sessionStore.set(null)
  }

  const { status, payload } = attempt
  if (status >= 200 && status < 300 && payload?.success) {
    return { data: payload.data as T, message: payload.message }
  }

  throw new ApiError(
    payload?.message || defaultMessages[status] || `Request failed with status ${status}.`,
    status,
    payload?.errors,
  )
}

// Builds "?a=1&b=x" from an object, skipping empty values.
export function toQueryString(params: object): string {
  const search = new URLSearchParams()
  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== '') {
      search.set(key, String(value))
    }
  }
  const text = search.toString()
  return text ? `?${text}` : ''
}
