interface PaginationProps {
  page: number
  totalPages: number
  onChange: (page: number) => void
}

// Page numbers for a PagedResult: first, last, and two pages around the current one.
export function Pagination({ page, totalPages, onChange }: PaginationProps) {
  if (totalPages <= 1) return null

  const pages = Array.from({ length: totalPages }, (_, index) => index + 1).filter(
    (number) => number === 1 || number === totalPages || Math.abs(number - page) <= 2,
  )

  const items: (number | 'gap')[] = []
  pages.forEach((number, index) => {
    if (index > 0 && number - pages[index - 1] > 1) items.push('gap')
    items.push(number)
  })

  return (
    <nav aria-label="Pages">
      <ul className="pagination justify-content-center mb-0">
        <li className={`page-item${page <= 1 ? ' disabled' : ''}`}>
          <button type="button" className="page-link" onClick={() => onChange(page - 1)}>
            <i className="bi bi-chevron-left" />
          </button>
        </li>
        {items.map((item, index) =>
          item === 'gap' ? (
            <li key={`gap-${index}`} className="page-item disabled">
              <span className="page-link">…</span>
            </li>
          ) : (
            <li key={item} className={`page-item${item === page ? ' active' : ''}`}>
              <button type="button" className="page-link" onClick={() => onChange(item)}>
                {item}
              </button>
            </li>
          ),
        )}
        <li className={`page-item${page >= totalPages ? ' disabled' : ''}`}>
          <button type="button" className="page-link" onClick={() => onChange(page + 1)}>
            <i className="bi bi-chevron-right" />
          </button>
        </li>
      </ul>
    </nav>
  )
}
