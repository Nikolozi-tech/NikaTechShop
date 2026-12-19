import { useSyncExternalStore } from 'react'
import { toastStore } from './toastStore'

const icons = { success: 'bi-check-circle-fill', danger: 'bi-x-octagon-fill', info: 'bi-info-circle-fill' }

export function Toasts() {
  const toasts = useSyncExternalStore(toastStore.subscribe, toastStore.getSnapshot)

  return (
    <div className="toast-container position-fixed bottom-0 end-0 p-3">
      {toasts.map((toast) => (
        <div key={toast.id} className={`toast show border-0 text-bg-${toast.kind}`} role="alert">
          <div className="d-flex">
            <div className="toast-body">
              <i className={`bi ${icons[toast.kind]} me-2`} />
              {toast.message}
              {toast.details.length > 0 && (
                <ul className="mb-0 mt-2 ps-3 small">
                  {toast.details.map((detail) => (
                    <li key={detail}>{detail}</li>
                  ))}
                </ul>
              )}
            </div>
            <button
              type="button"
              className="btn-close btn-close-white me-2 m-auto"
              aria-label="Close"
              onClick={() => toastStore.dismiss(toast.id)}
            />
          </div>
        </div>
      ))}
    </div>
  )
}
