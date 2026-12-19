import type { ReactNode } from 'react'
import { Link, Navigate, useLocation } from 'react-router'
import { EmptyState } from '../components/common'
import { useAuth } from './AuthContext'

// Pages that need a logged-in user. Others are sent to /login and come back after.
export function RequireAuth({ children }: { children: ReactNode }) {
  const { session } = useAuth()
  const location = useLocation()
  if (!session) return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />
  return children
}

// Admin pages. The backend checks the role too ([Authorize(Roles = "Admin")]);
// this only hides pages a customer could not use anyway.
export function RequireAdmin({ children }: { children: ReactNode }) {
  const { session, isAdmin } = useAuth()
  const location = useLocation()
  if (!session) return <Navigate to="/login" replace state={{ from: location.pathname }} />
  if (!isAdmin) {
    return (
      <EmptyState icon="bi-shield-lock" title="Admins only">
        <p>You are logged in as {session.email} with the {session.role} role.</p>
        <Link to="/" className="btn btn-primary">
          Back to the shop
        </Link>
      </EmptyState>
    )
  }
  return children
}
