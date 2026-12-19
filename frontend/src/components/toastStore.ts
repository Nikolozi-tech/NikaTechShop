import { ApiError } from '../api/client'

// Pop-up messages in the bottom-right corner.
// Success messages are the backend's own `message` text, so you see what the API said.

export type ToastKind = 'success' | 'danger' | 'info'

export interface Toast {
  id: number
  kind: ToastKind
  message: string
  details: string[]
}

let toasts: Toast[] = []
let nextId = 1
const listeners = new Set<() => void>()

function notify() {
  listeners.forEach((listener) => listener())
}

export const toastStore = {
  getSnapshot: () => toasts,
  subscribe(listener: () => void) {
    listeners.add(listener)
    return () => {
      listeners.delete(listener)
    }
  },
  dismiss(id: number) {
    toasts = toasts.filter((toast) => toast.id !== id)
    notify()
  },
}

export function showToast(kind: ToastKind, message: string, details: string[] = []) {
  const id = nextId++
  toasts = [...toasts, { id, kind, message, details }]
  notify()
  setTimeout(() => toastStore.dismiss(id), kind === 'danger' ? 8000 : 4000)
}

// Shows any error from an API call, including the validation messages per field.
export function showError(error: unknown) {
  if (error instanceof ApiError) {
    const details = Object.entries(error.errors).flatMap(([field, messages]) =>
      messages.map((message) => `${field}: ${message}`),
    )
    const status = error.status ? ` (${error.status})` : ''
    showToast('danger', `${error.message}${status}`, details)
  } else {
    showToast('danger', error instanceof Error ? error.message : 'Something went wrong.')
  }
}
