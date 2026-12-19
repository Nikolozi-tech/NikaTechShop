import { useEffect, useState, type FormEvent } from 'react'
import { Link, useParams, useSearchParams } from 'react-router'
import { categoriesApi, productsApi } from '../api/endpoints'
import type { ProductQuery } from '../api/types'
import { useAuth } from '../auth/AuthContext'
import { EmptyState, ErrorAlert, Loading } from '../components/common'
import { Pagination } from '../components/Pagination'
import { ProductCard } from '../components/ProductCard'
import { categoryIcon } from '../utils/format'
import { useAsync } from '../utils/useAsync'

const PAGE_SIZES = [6, 12, 24, 48]

// The shop page. Two routes use it:
//   /                 -> GET /api/products?search=&minPrice=&maxPrice=&page=&pageSize=
//   /categories/:id   -> GET /api/categories/{id}/products (same filters)
// Filters live in the URL, so Back/Forward and copied links keep them.
export function CatalogPage() {
  const { isAdmin } = useAuth()
  const { categoryId: categoryParam } = useParams()
  const categoryId = categoryParam ? Number(categoryParam) : undefined
  const [params, setParams] = useSearchParams()

  const search = params.get('search') ?? ''
  const minPrice = params.get('minPrice') ?? ''
  const maxPrice = params.get('maxPrice') ?? ''
  const page = Number(params.get('page')) || 1
  const pageSize = Number(params.get('pageSize')) || 12

  // Change some filters; any change other than the page goes back to page 1.
  const updateParams = (changes: Record<string, string | undefined>) => {
    const next = new URLSearchParams(params)
    for (const [key, value] of Object.entries(changes)) {
      if (value) next.set(key, value)
      else next.delete(key)
    }
    if (!('page' in changes)) next.delete('page')
    setParams(next)
  }

  // Search box: wait until typing stops for 400 ms before calling the API.
  const [searchText, setSearchText] = useState(search)
  useEffect(() => setSearchText(search), [search])
  useEffect(() => {
    if (searchText === search) return
    const timer = setTimeout(() => updateParams({ search: searchText.trim() || undefined }), 400)
    return () => clearTimeout(timer)
  }, [searchText]) // only typing restarts the timer

  const [priceFrom, setPriceFrom] = useState(minPrice)
  const [priceTo, setPriceTo] = useState(maxPrice)
  useEffect(() => {
    setPriceFrom(minPrice)
    setPriceTo(maxPrice)
  }, [minPrice, maxPrice])

  const categories = useAsync(() => categoriesApi.list().then((result) => result.data), [])
  const category = useAsync(
    () => (categoryId ? categoriesApi.get(categoryId).then((result) => result.data) : Promise.resolve(null)),
    [categoryId],
  )

  const query: ProductQuery = {
    search: search || undefined,
    minPrice: minPrice === '' ? undefined : Number(minPrice),
    maxPrice: maxPrice === '' ? undefined : Number(maxPrice),
    page,
    pageSize,
  }
  const products = useAsync(
    () =>
      (categoryId ? categoriesApi.products(categoryId, query) : productsApi.list(query)).then((result) => result.data),
    [categoryId, search, minPrice, maxPrice, page, pageSize],
  )

  const onPriceSubmit = (event: FormEvent) => {
    event.preventDefault()
    updateParams({ minPrice: priceFrom || undefined, maxPrice: priceTo || undefined })
  }

  const filtersActive = Boolean(search || minPrice || maxPrice)
  const keepFilters = (() => {
    const next = new URLSearchParams(params)
    next.delete('page')
    const text = next.toString()
    return text ? `?${text}` : ''
  })()

  return (
    <div className="row g-4">
      <aside className="col-lg-3">
        <div className="card shadow-sm mb-3">
          <div className="card-header fw-semibold">
            <i className="bi bi-grid me-2" />
            Categories
          </div>
          <div className="list-group list-group-flush">
            <Link
              to={`/${keepFilters}`}
              className={`list-group-item list-group-item-action${categoryId ? '' : ' active'}`}
            >
              <i className="bi bi-collection me-2" />
              All products
            </Link>
            {categories.data?.map((item) => (
              <Link
                key={item.id}
                to={`/categories/${item.id}${keepFilters}`}
                className={`list-group-item list-group-item-action${item.id === categoryId ? ' active' : ''}`}
              >
                <i className={`bi ${categoryIcon(item.name)} me-2`} />
                {item.name}
              </Link>
            ))}
            {categories.loading && <div className="list-group-item text-secondary small">Loading...</div>}
          </div>
        </div>

        <form className="card shadow-sm" onSubmit={onPriceSubmit} noValidate>
          <div className="card-header fw-semibold">
            <i className="bi bi-funnel me-2" />
            Price (₾)
          </div>
          <div className="card-body">
            <div className="d-flex gap-2 mb-2">
              <input
                type="number"
                className="form-control form-control-sm"
                placeholder="Min"
                value={priceFrom}
                onChange={(event) => setPriceFrom(event.target.value)}
                aria-label="Minimum price"
              />
              <input
                type="number"
                className="form-control form-control-sm"
                placeholder="Max"
                value={priceTo}
                onChange={(event) => setPriceTo(event.target.value)}
                aria-label="Maximum price"
              />
            </div>
            <button type="submit" className="btn btn-sm btn-outline-primary w-100">
              Apply
            </button>
          </div>
        </form>
      </aside>

      <section className="col-lg-9">
        <div className="d-flex flex-wrap justify-content-between align-items-end gap-3 mb-3">
          <div>
            <h1 className="h3 mb-0">
              {categoryId ? (category.data?.name ?? 'Category') : 'All products'}
            </h1>
            <small className="text-secondary">
              {products.data ? `${products.data.totalCount} product(s) found` : '\u00a0'}
            </small>
          </div>
          <div className="d-flex gap-2 align-items-center">
            <div className="input-group input-group-sm search-box">
              <span className="input-group-text">
                <i className="bi bi-search" />
              </span>
              <input
                type="search"
                className="form-control"
                placeholder="Search products"
                value={searchText}
                onChange={(event) => setSearchText(event.target.value)}
              />
            </div>
            <select
              className="form-select form-select-sm w-auto"
              value={pageSize}
              onChange={(event) => updateParams({ pageSize: event.target.value })}
              aria-label="Products per page"
            >
              {PAGE_SIZES.map((size) => (
                <option key={size} value={size}>
                  {size} / page
                </option>
              ))}
            </select>
          </div>
        </div>

        {filtersActive && (
          <div className="d-flex flex-wrap gap-2 mb-3 small">
            {search && <span className="badge text-bg-primary">Search: {search}</span>}
            {minPrice && <span className="badge text-bg-primary">From {minPrice} ₾</span>}
            {maxPrice && <span className="badge text-bg-primary">To {maxPrice} ₾</span>}
            <button
              type="button"
              className="btn btn-link btn-sm p-0"
              onClick={() => updateParams({ search: undefined, minPrice: undefined, maxPrice: undefined })}
            >
              Clear filters
            </button>
          </div>
        )}

        {category.error !== null && <ErrorAlert error={category.error} />}
        {products.error !== null && <ErrorAlert error={products.error} onRetry={products.reload} />}
        {products.loading && !products.data && <Loading text="Loading products..." />}

        {products.data && products.error === null && products.data.items.length === 0 && (
          <EmptyState icon="bi-search" title="No products found">
            {filtersActive ? (
              <p>Try other filters.</p>
            ) : isAdmin ? (
              <Link to="/admin/products" className="btn btn-primary">
                Add products in the admin panel
              </Link>
            ) : (
              <p>The shop has no products yet.</p>
            )}
          </EmptyState>
        )}

        {products.data && products.error === null && products.data.items.length > 0 && (
          <div className={products.loading ? 'opacity-50' : ''}>
            <div className="row row-cols-1 row-cols-sm-2 row-cols-xl-3 g-3 mb-4">
              {products.data.items.map((product) => (
                <div className="col" key={product.id}>
                  <ProductCard product={product} />
                </div>
              ))}
            </div>
            <Pagination
              page={products.data.page}
              totalPages={products.data.totalPages}
              onChange={(next) => updateParams({ page: String(next) })}
            />
          </div>
        )}
      </section>
    </div>
  )
}
