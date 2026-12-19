// A small in-memory log of every API call, shown in the "API log" panel.
// It lets you see which endpoint a button calls and what the backend answered.

export interface ActivityEntry {
  id: number
  time: Date
  method: string
  path: string
  status: number // 0 = the request never reached the server
  durationMs: number
  message: string
}

const MAX_ENTRIES = 50

let entries: ActivityEntry[] = []
let nextId = 1
const listeners = new Set<() => void>()

export const activityStore = {
  getSnapshot: () => entries,
  subscribe(listener: () => void) {
    listeners.add(listener)
    return () => {
      listeners.delete(listener)
    }
  },
  add(entry: Omit<ActivityEntry, 'id' | 'time'>) {
    entries = [{ ...entry, id: nextId++, time: new Date() }, ...entries].slice(0, MAX_ENTRIES)
    listeners.forEach((listener) => listener())
  },
  clear() {
    entries = []
    listeners.forEach((listener) => listener())
  },
}
