import type { ReactNode } from 'react'
import { ApiError } from '../api/client'
import type { OrderStatus } from '../api/types'

export function Loading({ text = 'Loading...' }: { text?: string }) {
  return (
    <div className="d-flex align-items-center gap-2 text-secondary py-5 justify-content-center">
      <div className="spinner-border spinner-border-sm" role="status" />
      <span>{text}</span>
    </div>
  )
}

// Shows a failed load: the backend message, the status code and the field errors.
// In a form, pass `fields`: errors shown under those inputs are not repeated in the alert.
export function ErrorAlert({ error, onRetry, fields = [] }: { error: unknown; onRetry?: () => void; fields?: string[] }) {
  const message = error instanceof Error ? error.message : 'Something went wrong.'
  const shownUnderInputs = new Set(fields.map((field) => field.toLowerCase()))
  const fieldErrors = (error instanceof ApiError ? Object.entries(error.errors) : []).filter(
    ([field]) => !shownUnderInputs.has(field.toLowerCase()),
  )
  return (
    <div className="alert alert-danger d-flex justify-content-between align-items-start gap-3">
      <div>
        <div className="fw-semibold">
          <i className="bi bi-exclamation-triangle me-2" />
          {message}
          {error instanceof ApiError && error.status > 0 && (
            <span className="badge text-bg-danger ms-2">{error.status}</span>
          )}
        </div>
        {fieldErrors.length > 0 && (
          <ul className="mb-0 mt-2 small">
            {fieldErrors.map(([field, messages]) => (
              <li key={field}>
                <strong>{field}</strong>: {messages.join(' ')}
              </li>
            ))}
          </ul>
        )}
      </div>
      {onRetry && (
        <button type="button" className="btn btn-sm btn-outline-danger" onClick={onRetry}>
          Retry
        </button>
      )}
    </div>
  )
}

export function EmptyState({ icon, title, children }: { icon: string; title: string; children?: ReactNode }) {
  return (
    <div className="text-center text-secondary py-5">
      <i className={`bi ${icon} display-4 d-block mb-3`} />
      <h5 className="text-body">{title}</h5>
      {children}
    </div>
  )
}

const statusColors: Record<OrderStatus, string> = {
  Pending: 'warning',
  Paid: 'info',
  Shipped: 'primary',
  Delivered: 'success',
  Cancelled: 'secondary',
}

export function OrderStatusBadge({ status }: { status: OrderStatus }) {
  return <span className={`badge text-bg-${statusColors[status] ?? 'secondary'}`}>{status}</span>
}

export function RoleBadge({ role }: { role: string }) {
  return <span className={`badge ${role === 'Admin' ? 'text-bg-danger' : 'text-bg-secondary'}`}>{role}</span>
}

export function StockBadge({ stock }: { stock: number }) {
  if (stock <= 0) return <span className="badge text-bg-secondary">Out of stock</span>
  if (stock < 5) return <span className="badge text-bg-warning">Only {stock} left</span>
  return <span className="badge text-bg-success">In stock: {stock}</span>
}

// Field errors from the backend use C# property names ("Password"),
// so we compare without caring about upper/lower case.
export function errorsFor(error: unknown, field: string): string[] {
  if (!(error instanceof ApiError)) return []
  const match = Object.entries(error.errors).find(
    ([key]) => key.toLowerCase() === field.toLowerCase() || key.toLowerCase().endsWith(`.${field.toLowerCase()}`),
  )
  return match?.[1] ?? []
}

export function FieldErrors({ error, field }: { error: unknown; field: string }) {
  const messages = errorsFor(error, field)
  if (messages.length === 0) return null
  return <div className="invalid-feedback d-block">{messages.join(' ')}</div>
}

export function invalidClass(error: unknown, field: string): string {
  return errorsFor(error, field).length > 0 ? ' is-invalid' : ''
}
