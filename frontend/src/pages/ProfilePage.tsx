import { useEffect, useState } from 'react'
import { refreshSession } from '../api/client'
import { authApi } from '../api/endpoints'
import { useAuth } from '../auth/AuthContext'
import { ErrorAlert, Loading, RoleBadge } from '../components/common'
import { showToast } from '../components/toastStore'
import { formatDate, parseApiDate } from '../utils/format'
import { useAsync } from '../utils/useAsync'

function useNow(intervalMs: number): number {
  const [now, setNow] = useState(() => Date.now())
  useEffect(() => {
    const timer = setInterval(() => setNow(Date.now()), intervalMs)
    return () => clearInterval(timer)
  }, [intervalMs])
  return now
}

function formatRemaining(ms: number): string {
  if (ms <= 0) return 'expired'
  const minutes = Math.floor(ms / 60_000)
  const seconds = Math.floor((ms % 60_000) / 1000)
  return `${Math.floor(minutes / 60)}h ${minutes % 60}m ${seconds}s`
}

export function ProfilePage() {
  const { session } = useAuth()
  const me = useAsync(() => authApi.me().then((result) => result.data), [])
  const now = useNow(1000)
  const [refreshing, setRefreshing] = useState(false)

  if (!session) return null
  const expiresAt = parseApiDate(session.expiresAt)

  const onRefresh = async () => {
    setRefreshing(true)
    const ok = await refreshSession()
    setRefreshing(false)
    if (ok) showToast('success', 'Token refreshed successfully.')
    else showToast('danger', 'The refresh token was refused. Please log in again.')
  }

  const onCopy = async () => {
    await navigator.clipboard.writeText(session.token)
    showToast('info', 'Token copied. In Swagger, Authorize → paste it without "Bearer".')
  }

  return (
    <div className="row g-4">
      <div className="col-lg-5">
        <div className="card shadow-sm h-100">
          <div className="card-body">
            <h1 className="h4">
              <i className="bi bi-person-circle me-2" />
              My profile
            </h1>
            <p className="text-secondary small">
              From <code>GET /api/auth/me</code>, read from the database with the user id inside the token.
            </p>
            {me.loading && <Loading />}
            {me.error !== null && <ErrorAlert error={me.error} onRetry={me.reload} />}
            {me.data && (
              <dl className="row mb-0">
                <dt className="col-4">Id</dt>
                <dd className="col-8">{me.data.id}</dd>
                <dt className="col-4">Name</dt>
                <dd className="col-8">{me.data.fullName}</dd>
                <dt className="col-4">Email</dt>
                <dd className="col-8">{me.data.email}</dd>
                <dt className="col-4">Role</dt>
                <dd className="col-8">
                  <RoleBadge role={me.data.role} />
                  {me.data.role !== session.role && (
                    <div className="small text-warning-emphasis mt-1">
                      Your token still says {session.role}. Refresh the token or log in again to get the new role.
                    </div>
                  )}
                </dd>
                <dt className="col-4">Member since</dt>
                <dd className="col-8">{formatDate(me.data.createdAt)}</dd>
              </dl>
            )}
          </div>
        </div>
      </div>

      <div className="col-lg-7">
        <div className="card shadow-sm h-100">
          <div className="card-body">
            <h2 className="h4">
              <i className="bi bi-key me-2" />
              Session (JWT)
            </h2>
            <p className="text-secondary small">
              The access token is sent as <code>Authorization: Bearer …</code> with every call. When it
              expires, the site trades the refresh token for a new pair at <code>POST /api/auth/refresh</code>.
            </p>
            <dl className="row">
              <dt className="col-sm-4">Role in token</dt>
              <dd className="col-sm-8">
                <RoleBadge role={session.role} />
              </dd>
              <dt className="col-sm-4">Expires</dt>
              <dd className="col-sm-8">
                {expiresAt.toLocaleString('en-GB')}{' '}
                <span className="text-secondary">({formatRemaining(expiresAt.getTime() - now)})</span>
              </dd>
              <dt className="col-sm-4">Access token</dt>
              <dd className="col-sm-8 font-monospace small text-break">{session.token.slice(0, 40)}…</dd>
              <dt className="col-sm-4">Refresh token</dt>
              <dd className="col-sm-8 font-monospace small text-break">{session.refreshToken.slice(0, 24)}…</dd>
            </dl>
            <div className="d-flex flex-wrap gap-2">
              <button type="button" className="btn btn-primary" onClick={onRefresh} disabled={refreshing}>
                {refreshing && <span className="spinner-border spinner-border-sm me-2" />}
                <i className="bi bi-arrow-repeat me-1" />
                Refresh tokens now
              </button>
              <button type="button" className="btn btn-outline-secondary" onClick={onCopy}>
                <i className="bi bi-clipboard me-1" />
                Copy access token for Swagger
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}
