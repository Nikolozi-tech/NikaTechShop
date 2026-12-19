import { useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { useAuth } from '../auth/AuthContext'
import { ErrorAlert, FieldErrors, invalidClass } from '../components/common'
import { showToast } from '../components/toastStore'

// Forms use noValidate: the browser does not check the fields, so you can
// see the backend's own validation ([Required], [EmailAddress], [StringLength]).
export function LoginPage() {
  const { session, login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const from = (location.state as { from?: string } | null)?.from ?? '/'

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<unknown>(null)
  const [busy, setBusy] = useState(false)

  if (session && !busy) return <Navigate to={from} replace />

  const onSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setBusy(true)
    setError(null)
    try {
      const message = await login({ email, password })
      showToast('success', message)
      navigate(from, { replace: true })
    } catch (reason) {
      setError(reason)
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="row justify-content-center">
      <div className="col-md-7 col-lg-5">
        <div className="card shadow-sm">
          <div className="card-body p-4">
            <h1 className="h3 mb-1">Log in</h1>
            <p className="text-secondary">
              Calls <code>POST /api/auth/login</code> and stores the JWT and refresh token.
            </p>

            {error !== null && <ErrorAlert error={error} fields={['email', 'password']} />}

            <form onSubmit={onSubmit} noValidate>
              <div className="mb-3">
                <label className="form-label" htmlFor="email">
                  Email
                </label>
                <input
                  id="email"
                  type="email"
                  className={`form-control${invalidClass(error, 'email')}`}
                  value={email}
                  onChange={(event) => setEmail(event.target.value)}
                  autoComplete="username"
                  autoFocus
                />
                <FieldErrors error={error} field="email" />
              </div>
              <div className="mb-4">
                <label className="form-label" htmlFor="password">
                  Password
                </label>
                <input
                  id="password"
                  type="password"
                  className={`form-control${invalidClass(error, 'password')}`}
                  value={password}
                  onChange={(event) => setPassword(event.target.value)}
                  autoComplete="current-password"
                />
                <FieldErrors error={error} field="password" />
              </div>
              <button type="submit" className="btn btn-primary w-100" disabled={busy}>
                {busy && <span className="spinner-border spinner-border-sm me-2" />}
                Log in
              </button>
            </form>

            <p className="text-center text-secondary mt-3 mb-0">
              No account? <Link to="/register" state={location.state}>Register</Link>
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}
