import { createContext, useContext, useEffect, useSyncExternalStore, type ReactNode } from 'react'
import { authApi } from '../api/endpoints'
import type { LoginRequest, RegisterRequest } from '../api/types'
import { sessionFrom, sessionStore, type Session } from './session'

interface AuthContextValue {
  session: Session | null
  isAdmin: boolean
  login: (request: LoginRequest) => Promise<string>
  register: (request: RegisterRequest) => Promise<string>
  logout: () => void
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const session = useSyncExternalStore(sessionStore.subscribe, sessionStore.get)

  // On page load, check the saved token is still accepted (GET /api/auth/me).
  // If it expired, the API client refreshes it or logs the user out.
  useEffect(() => {
    if (sessionStore.get()) authApi.me().catch(() => {})
  }, [])

  const value: AuthContextValue = {
    session,
    isAdmin: session?.role === 'Admin',
    async login(request) {
      const result = await authApi.login(request)
      sessionStore.set(sessionFrom(result.data))
      return result.message
    },
    async register(request) {
      const result = await authApi.register(request)
      sessionStore.set(sessionFrom(result.data))
      return result.message
    },
    // The API has no logout endpoint: forgetting the tokens is enough here.
    logout() {
      sessionStore.set(null)
    },
  }

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth must be used inside <AuthProvider>.')
  return context
}
