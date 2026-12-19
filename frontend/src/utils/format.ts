const priceFormat = new Intl.NumberFormat('en-US', {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
})

export function formatPrice(value: number): string {
  return `${priceFormat.format(value)} ₾`
}

// The API stores times in UTC, but dates read back from SQL Server come
// without a "Z" at the end. Without it the browser would read them as
// local time, so we add it.
export function parseApiDate(value: string): Date {
  const hasZone = /(Z|[+-]\d\d:\d\d)$/.test(value)
  return new Date(hasZone ? value : `${value}Z`)
}

export function formatDate(value: string): string {
  return parseApiDate(value).toLocaleString('en-GB', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })
}

// Products have no pictures in the API, so each gets an icon from its category name.
// Checked in order, so "headphones" must come before "phone".
const categoryIcons: [string, string][] = [
  ['headphone', 'bi-headphones'],
  ['earbud', 'bi-earbuds'],
  ['laptop', 'bi-laptop'],
  ['notebook', 'bi-laptop'],
  ['phone', 'bi-phone'],
  ['mobile', 'bi-phone'],
  ['tablet', 'bi-tablet'],
  ['monitor', 'bi-display'],
  ['display', 'bi-display'],
  ['tv', 'bi-tv'],
  ['audio', 'bi-headphones'],
  ['speaker', 'bi-speaker'],
  ['keyboard', 'bi-keyboard'],
  ['mouse', 'bi-mouse'],
  ['camera', 'bi-camera'],
  ['watch', 'bi-smartwatch'],
  ['gaming', 'bi-controller'],
  ['console', 'bi-controller'],
  ['storage', 'bi-device-hdd'],
  ['drive', 'bi-device-hdd'],
  ['printer', 'bi-printer'],
  ['network', 'bi-router'],
  ['router', 'bi-router'],
  ['component', 'bi-cpu'],
  ['accessor', 'bi-plug'],
]

export function categoryIcon(categoryName: string): string {
  const name = categoryName.toLowerCase()
  return categoryIcons.find(([keyword]) => name.includes(keyword))?.[1] ?? 'bi-box-seam'
}
