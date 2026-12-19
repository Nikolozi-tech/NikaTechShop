import { useSyncExternalStore } from 'react'
import { activityStore } from '../api/activity'

function statusColor(status: number): string {
  if (status === 0 || status >= 500) return 'danger'
  if (status >= 400) return 'warning'
  return 'success'
}

const methodColors: Record<string, string> = {
  GET: 'text-primary',
  POST: 'text-success',
  PUT: 'text-warning-emphasis',
  DELETE: 'text-danger',
}

// Side panel listing the latest API calls: method, URL, status code, time and message.
export function ApiActivityPanel({ open, onClose }: { open: boolean; onClose: () => void }) {
  const entries = useSyncExternalStore(activityStore.subscribe, activityStore.getSnapshot)

  return (
    <>
      <div
        className={`offcanvas offcanvas-end api-activity${open ? ' show' : ''}`}
        tabIndex={-1}
        aria-labelledby="api-activity-title"
        style={{ visibility: open ? 'visible' : 'hidden' }}
      >
        <div className="offcanvas-header border-bottom">
          <h5 className="offcanvas-title" id="api-activity-title">
            <i className="bi bi-activity me-2" />
            API log
          </h5>
          <div className="d-flex align-items-center gap-3 ms-auto">
            <button type="button" className="btn btn-sm btn-outline-secondary" onClick={activityStore.clear}>
              Clear
            </button>
            <button type="button" className="btn-close m-0" aria-label="Close" onClick={onClose} />
          </div>
        </div>
        <div className="offcanvas-body p-0">
          {entries.length === 0 ? (
            <p className="text-secondary p-3 mb-0">No requests yet. Use the site and every API call shows up here.</p>
          ) : (
            <ul className="list-group list-group-flush small">
              {entries.map((entry) => (
                <li key={entry.id} className="list-group-item">
                  <div className="d-flex justify-content-between align-items-center gap-2">
                    <span className="text-truncate font-monospace">
                      <strong className={methodColors[entry.method]}>{entry.method}</strong> {entry.path}
                    </span>
                    <span className={`badge text-bg-${statusColor(entry.status)}`}>
                      {entry.status === 0 ? 'no answer' : entry.status}
                    </span>
                  </div>
                  <div className="d-flex justify-content-between text-secondary mt-1 gap-2">
                    <span className="text-truncate">{entry.message}</span>
                    <span className="text-nowrap">
                      {entry.durationMs} ms · {entry.time.toLocaleTimeString('en-GB')}
                    </span>
                  </div>
                </li>
              ))}
            </ul>
          )}
        </div>
      </div>
      {open && <div className="offcanvas-backdrop fade show" onClick={onClose} />}
    </>
  )
}

export function useActivityErrorCount(): number {
  const entries = useSyncExternalStore(activityStore.subscribe, activityStore.getSnapshot)
  return entries.filter((entry) => entry.status === 0 || entry.status >= 400).length
}
