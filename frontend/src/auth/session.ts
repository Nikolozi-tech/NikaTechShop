import type { AuthResponse, Role } from '../api/types'

// What we keep after login: the two tokens and who the user is.
// Stored in localStorage, so a page reload keeps you logged in.
export interface Session {
  token: string
  refreshToken: string
  expiresAt: string
  fullName: string
  email: string
  role: Role
}

const STORAGE_KEY = 'nikatechshop.session'

function load(): Session | null {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    return raw ? (JSON.parse(raw) as Session) : null
  } catch {
    return null
  }
}

let current = load()
const listeners = new Set<() => void>()

function notify() {
  listeners.forEach((listener) => listener())
}

export const sessionStore = {
  get: () => current,
  set(session: Session | null) {
    current = session
    if (session) {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(session))
    } else {
      localStorage.removeItem(STORAGE_KEY)
    }
    notify()
  },
  subscribe(listener: () => void) {
    listeners.add(listener)
    return () => {
      listeners.delete(listener)
    }
  },
}

export function sessionFrom(response: AuthResponse): Session {
  return {
    token: response.token,
    refreshToken: response.refreshToken,
    expiresAt: response.expiresAt,
    fullName: response.fullName,
    email: response.email,
    role: response.role,
  }
}

// Logging in or out in one tab updates the other open tabs too.
window.addEventListener('storage', (event) => {
  if (event.key === STORAGE_KEY) {
    current = load()
    notify()
  }
})
