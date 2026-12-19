import { useCallback, useEffect, useState } from 'react'

interface AsyncState<T> {
  data: T | null
  error: unknown
  loading: boolean
  reload: () => void
}

// Loads data when the component appears and again when `deps` change.
// `reload()` fetches again, e.g. after a create or delete.
export function useAsync<T>(load: () => Promise<T>, deps: unknown[]): AsyncState<T> {
  const [data, setData] = useState<T | null>(null)
  const [error, setError] = useState<unknown>(null)
  const [loading, setLoading] = useState(true)
  const [version, setVersion] = useState(0)

  // A new `load` function is created on every render; only `deps` decide when to fetch again.
  const stableLoad = useCallback(load, deps)

  useEffect(() => {
    let cancelled = false
    setLoading(true)
    setError(null)
    stableLoad()
      .then((result) => {
        if (!cancelled) setData(result)
      })
      .catch((reason: unknown) => {
        if (!cancelled) setError(reason)
      })
      .finally(() => {
        if (!cancelled) setLoading(false)
      })
    // A newer request started (filters changed): ignore this one's answer.
    return () => {
      cancelled = true
    }
  }, [stableLoad, version])

  const reload = useCallback(() => setVersion((value) => value + 1), [])

  return { data, error, loading, reload }
}
