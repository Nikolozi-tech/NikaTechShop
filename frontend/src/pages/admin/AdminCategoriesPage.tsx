import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { categoriesApi } from '../../api/endpoints'
import type { CategoryResponse } from '../../api/types'
import { EmptyState, ErrorAlert, FieldErrors, Loading, invalidClass } from '../../components/common'
import { showError, showToast } from '../../components/toastStore'
import { categoryIcon } from '../../utils/format'
import { useAsync } from '../../utils/useAsync'

// POST/PUT/DELETE /api/categories. The API refuses duplicate names (409)
// and deleting a category that still has products (409).
export function AdminCategoriesPage() {
  const categories = useAsync(() => categoriesApi.list().then((result) => result.data), [])
  const [name, setName] = useState('')
  const [createError, setCreateError] = useState<unknown>(null)
  const [editingId, setEditingId] = useState<number | null>(null)

  const onCreate = async (event: FormEvent) => {
    event.preventDefault()
    setCreateError(null)
    try {
      const result = await categoriesApi.create({ name })
      showToast('success', result.message)
      setName('')
      categories.reload()
    } catch (error) {
      setCreateError(error)
    }
  }

  const onDelete = async (category: CategoryResponse) => {
    if (!window.confirm(`Delete category "${category.name}"?`)) return
    try {
      const result = await categoriesApi.remove(category.id)
      showToast('success', result.message)
      categories.reload()
    } catch (error) {
      showError(error)
    }
  }

  return (
    <div className="row g-4">
      <div className="col-lg-4">
        <form className="card shadow-sm" onSubmit={onCreate} noValidate>
          <div className="card-body">
            <h2 className="h5">New category</h2>
            {createError !== null && <ErrorAlert error={createError} fields={['name']} />}
            <label className="form-label" htmlFor="category-name">
              Name
            </label>
            <input
              id="category-name"
              className={`form-control${invalidClass(createError, 'name')}`}
              value={name}
              onChange={(event) => setName(event.target.value)}
              placeholder="e.g. Laptops"
            />
            <FieldErrors error={createError} field="name" />
            <button type="submit" className="btn btn-success w-100 mt-3">
              <i className="bi bi-plus-lg me-1" />
              Create
            </button>
          </div>
        </form>
      </div>

      <div className="col-lg-8">
        {categories.loading && !categories.data && <Loading />}
        {categories.error !== null && <ErrorAlert error={categories.error} onRetry={categories.reload} />}
        {categories.data?.length === 0 && <EmptyState icon="bi-tags" title="No categories yet" />}
        {categories.data && categories.data.length > 0 && (
          <div className="card shadow-sm">
            <ul className="list-group list-group-flush">
              {categories.data.map((category) =>
                editingId === category.id ? (
                  <EditRow
                    key={category.id}
                    category={category}
                    onDone={(saved) => {
                      setEditingId(null)
                      if (saved) categories.reload()
                    }}
                  />
                ) : (
                  <li key={category.id} className="list-group-item d-flex align-items-center gap-3">
                    <i className={`bi ${categoryIcon(category.name)} fs-5 text-primary`} />
                    <Link to={`/categories/${category.id}`} className="flex-grow-1 text-decoration-none">
                      {category.name}
                    </Link>
                    <span className="text-secondary small">id {category.id}</span>
                    <button
                      type="button"
                      className="btn btn-sm btn-outline-primary"
                      onClick={() => setEditingId(category.id)}
                    >
                      <i className="bi bi-pencil" /> Rename
                    </button>
                    <button type="button" className="btn btn-sm btn-outline-danger" onClick={() => onDelete(category)}>
                      <i className="bi bi-trash" /> Delete
                    </button>
                  </li>
                ),
              )}
            </ul>
          </div>
        )}
      </div>
    </div>
  )
}

function EditRow({ category, onDone }: { category: CategoryResponse; onDone: (saved: boolean) => void }) {
  const [name, setName] = useState(category.name)
  const [error, setError] = useState<unknown>(null)

  const onSave = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    try {
      const result = await categoriesApi.update(category.id, { name })
      showToast('success', result.message)
      onDone(true)
    } catch (reason) {
      setError(reason)
    }
  }

  return (
    <li className="list-group-item">
      <form className="d-flex gap-2 align-items-start" onSubmit={onSave} noValidate>
        <div className="flex-grow-1">
          <input
            className={`form-control form-control-sm${invalidClass(error, 'name')}`}
            value={name}
            onChange={(event) => setName(event.target.value)}
            autoFocus
            aria-label="Category name"
          />
          <FieldErrors error={error} field="name" />
          {error !== null && invalidClass(error, 'name') === '' && (
            <div className="invalid-feedback d-block">{error instanceof Error ? error.message : ''}</div>
          )}
        </div>
        <button type="submit" className="btn btn-sm btn-primary">
          Save
        </button>
        <button type="button" className="btn btn-sm btn-outline-secondary" onClick={() => onDone(false)}>
          Cancel
        </button>
      </form>
    </li>
  )
}
