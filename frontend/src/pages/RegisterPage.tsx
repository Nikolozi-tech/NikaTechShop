import { useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { useAuth } from '../auth/AuthContext'
import { ErrorAlert, FieldErrors, invalidClass } from '../components/common'
import { showToast } from '../components/toastStore'

export function RegisterPage() {
  const { session, register } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const from = (location.state as { from?: string } | null)?.from ?? '/'

  const [fullName, setFullName] = useState('')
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
      const message = await register({ fullName, email, password })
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
            <h1 className="h3 mb-1">Create an account</h1>
            <p className="text-secondary">
              Calls <code>POST /api/auth/register</code>. New users get the Customer role.
            </p>

            {error !== null && <ErrorAlert error={error} fields={['fullName', 'email', 'password']} />}

            <form onSubmit={onSubmit} noValidate>
              <div className="mb-3">
                <label className="form-label" htmlFor="fullName">
                  Full name
                </label>
                <input
                  id="fullName"
                  className={`form-control${invalidClass(error, 'fullName')}`}
                  value={fullName}
                  onChange={(event) => setFullName(event.target.value)}
                  autoComplete="name"
                  autoFocus
                />
                <FieldErrors error={error} field="fullName" />
              </div>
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
                  autoComplete="new-password"
                />
                <div className="form-text">At least 8 characters.</div>
                <FieldErrors error={error} field="password" />
              </div>
              <button type="submit" className="btn btn-primary w-100" disabled={busy}>
                {busy && <span className="spinner-border spinner-border-sm me-2" />}
                Register
              </button>
            </form>

            <p className="text-center text-secondary mt-3 mb-0">
              Already registered? <Link to="/login" state={location.state}>Log in</Link>
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}
