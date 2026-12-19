import { useEffect, useState, type FormEvent } from 'react'
import { Link, useSearchParams } from 'react-router'
import { categoriesApi, productsApi } from '../../api/endpoints'
import type { CategoryResponse, ProductRequest, ProductResponse } from '../../api/types'
import { EmptyState, ErrorAlert, FieldErrors, Loading, StockBadge, invalidClass } from '../../components/common'
import { Modal } from '../../components/Modal'
import { Pagination } from '../../components/Pagination'
import { showError, showToast } from '../../components/toastStore'
import { formatPrice } from '../../utils/format'
import { useAsync } from '../../utils/useAsync'

// The form keeps text, because number inputs can be empty while typing.
interface ProductForm {
  name: string
  description: string
  price: string
  stockQuantity: string
  categoryId: string
}

const emptyForm: ProductForm = { name: '', description: '', price: '', stockQuantity: '0', categoryId: '' }

function toForm(product: ProductResponse): ProductForm {
  return {
    name: product.name,
    description: product.description,
    price: String(product.price),
    stockQuantity: String(product.stockQuantity),
    categoryId: String(product.categoryId),
  }
}

// Empty fields become 0, so the API's [Range] checks answer instead of the browser.
function toRequest(form: ProductForm): ProductRequest {
  return {
    name: form.name,
    description: form.description,
    price: Number(form.price) || 0,
    stockQuantity: Number(form.stockQuantity) || 0,
    categoryId: Number(form.categoryId) || 0,
  }
}

// POST/PUT/DELETE /api/products, list from GET /api/products.
export function AdminProductsPage() {
  const [params, setParams] = useSearchParams()
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [searchText, setSearchText] = useState('')

  useEffect(() => {
    const timer = setTimeout(() => {
      setSearch(searchText.trim())
      setPage(1)
    }, 400)
    return () => clearTimeout(timer)
  }, [searchText])

  const products = useAsync(
    () => productsApi.list({ search: search || undefined, page, pageSize: 10 }).then((result) => result.data),
    [search, page],
  )
  const categories = useAsync(() => categoriesApi.list().then((result) => result.data), [])

  // null = closed, 'new' = create, a product = edit
  const [editing, setEditing] = useState<ProductResponse | 'new' | null>(null)

  // /admin/products?edit=5 (the "Edit" button on a product page) opens that product.
  const editId = Number(params.get('edit'))
  useEffect(() => {
    if (!editId) return
    productsApi
      .get(editId)
      .then((result) => setEditing(result.data))
      .catch(showError)
      .finally(() => setParams({}, { replace: true }))
  }, [editId, setParams])

  const onDelete = async (product: ProductResponse) => {
    if (!window.confirm(`Delete "${product.name}"?`)) return
    try {
      const result = await productsApi.remove(product.id)
      showToast('success', result.message)
      products.reload()
    } catch (error) {
      showError(error)
    }
  }

  return (
    <>
      <div className="d-flex flex-wrap justify-content-between gap-2 mb-3">
        <div className="input-group search-box">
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
        <button type="button" className="btn btn-success" onClick={() => setEditing('new')}>
          <i className="bi bi-plus-lg me-1" />
          New product
        </button>
      </div>

      {products.error !== null && <ErrorAlert error={products.error} onRetry={products.reload} />}
      {products.loading && !products.data && <Loading />}
      {products.data?.items.length === 0 && (
        <EmptyState icon="bi-box-seam" title="No products">
          {categories.data?.length === 0 ? (
            <p>
              Create a <Link to="/admin/categories">category</Link> first, then add products.
            </p>
          ) : (
            <p>Click “New product” to add one.</p>
          )}
        </EmptyState>
      )}

      {products.data && products.data.items.length > 0 && (
        <>
          <div className="card shadow-sm mb-3">
            <div className="table-responsive">
              <table className="table table-hover align-middle mb-0">
                <thead className="table-light">
                  <tr>
                    <th>Id</th>
                    <th>Name</th>
                    <th>Category</th>
                    <th className="text-end">Price</th>
                    <th>Stock</th>
                    <th className="text-end">Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {products.data.items.map((product) => (
                    <tr key={product.id}>
                      <td className="text-secondary">{product.id}</td>
                      <td>
                        <Link to={`/products/${product.id}`} className="text-decoration-none fw-semibold">
                          {product.name}
                        </Link>
                      </td>
                      <td>{product.categoryName}</td>
                      <td className="text-end text-nowrap">{formatPrice(product.price)}</td>
                      <td>
                        <StockBadge stock={product.stockQuantity} />
                      </td>
                      <td className="text-end text-nowrap">
                        <button
                          type="button"
                          className="btn btn-sm btn-outline-primary me-2"
                          onClick={() => setEditing(product)}
                        >
                          <i className="bi bi-pencil" /> Edit
                        </button>
                        <button
                          type="button"
                          className="btn btn-sm btn-outline-danger"
                          onClick={() => onDelete(product)}
                        >
                          <i className="bi bi-trash" /> Delete
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
          <Pagination page={products.data.page} totalPages={products.data.totalPages} onChange={setPage} />
        </>
      )}

      {editing !== null && (
        <ProductModal
          product={editing === 'new' ? null : editing}
          categories={categories.data ?? []}
          onClose={() => setEditing(null)}
          onSaved={() => {
            setEditing(null)
            products.reload()
          }}
        />
      )}
    </>
  )
}

function ProductModal({
  product,
  categories,
  onClose,
  onSaved,
}: {
  product: ProductResponse | null
  categories: CategoryResponse[]
  onClose: () => void
  onSaved: () => void
}) {
  const [form, setForm] = useState<ProductForm>(product ? toForm(product) : emptyForm)
  const [error, setError] = useState<unknown>(null)
  const [busy, setBusy] = useState(false)

  const set = (field: keyof ProductForm) => (event: { target: { value: string } }) =>
    setForm((current) => ({ ...current, [field]: event.target.value }))

  const onSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setBusy(true)
    setError(null)
    try {
      const result = product
        ? await productsApi.update(product.id, toRequest(form))
        : await productsApi.create(toRequest(form))
      showToast('success', result.message)
      onSaved()
    } catch (reason) {
      setError(reason)
    } finally {
      setBusy(false)
    }
  }

  return (
    <Modal
      title={product ? `Edit product #${product.id}` : 'New product'}
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn btn-outline-secondary" onClick={onClose}>
            Cancel
          </button>
          <button type="submit" form="product-form" className="btn btn-primary" disabled={busy}>
            {busy && <span className="spinner-border spinner-border-sm me-2" />}
            {product ? 'Save changes' : 'Create product'}
          </button>
        </>
      }
    >
      {error !== null && (
        <ErrorAlert error={error} fields={['name', 'categoryId', 'description', 'price', 'stockQuantity']} />
      )}
      <form id="product-form" onSubmit={onSubmit} noValidate>
        <div className="row g-3">
          <div className="col-md-8">
            <label className="form-label" htmlFor="name">
              Name
            </label>
            <input id="name" className={`form-control${invalidClass(error, 'name')}`} value={form.name} onChange={set('name')} />
            <FieldErrors error={error} field="name" />
          </div>
          <div className="col-md-4">
            <label className="form-label" htmlFor="categoryId">
              Category
            </label>
            <select
              id="categoryId"
              className={`form-select${invalidClass(error, 'categoryId')}`}
              value={form.categoryId}
              onChange={set('categoryId')}
            >
              <option value="">Choose...</option>
              {categories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.name}
                </option>
              ))}
            </select>
            <FieldErrors error={error} field="categoryId" />
          </div>
          <div className="col-12">
            <label className="form-label" htmlFor="description">
              Description
            </label>
            <textarea
              id="description"
              rows={3}
              className={`form-control${invalidClass(error, 'description')}`}
              value={form.description}
              onChange={set('description')}
            />
            <FieldErrors error={error} field="description" />
          </div>
          <div className="col-md-6">
            <label className="form-label" htmlFor="price">
              Price (₾)
            </label>
            <input
              id="price"
              type="number"
              step="0.01"
              className={`form-control${invalidClass(error, 'price')}`}
              value={form.price}
              onChange={set('price')}
            />
            <FieldErrors error={error} field="price" />
          </div>
          <div className="col-md-6">
            <label className="form-label" htmlFor="stockQuantity">
              Stock quantity
            </label>
            <input
              id="stockQuantity"
              type="number"
              className={`form-control${invalidClass(error, 'stockQuantity')}`}
              value={form.stockQuantity}
              onChange={set('stockQuantity')}
            />
            <FieldErrors error={error} field="stockQuantity" />
          </div>
        </div>
      </form>
    </Modal>
  )
}
