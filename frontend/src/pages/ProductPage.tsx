import { useState } from 'react'
import { Link, useParams } from 'react-router'
import { productsApi } from '../api/endpoints'
import { useAuth } from '../auth/AuthContext'
import { ErrorAlert, Loading, StockBadge } from '../components/common'
import { AddToCartButton, ProductThumb } from '../components/ProductCard'
import { formatPrice } from '../utils/format'
import { useAsync } from '../utils/useAsync'

// GET /api/products/{id}
export function ProductPage() {
  const id = Number(useParams().id)
  const { isAdmin } = useAuth()
  const product = useAsync(() => productsApi.get(id).then((result) => result.data), [id])
  // Not limited to the stock on purpose: try more than in stock and see the API refuse.
  const [quantity, setQuantity] = useState(1)

  if (product.loading) return <Loading />
  if (product.error !== null || !product.data) {
    return (
      <>
        <ErrorAlert error={product.error} onRetry={product.reload} />
        <Link to="/">← Back to the shop</Link>
      </>
    )
  }

  const item = product.data
  return (
    <>
      <nav aria-label="breadcrumb">
        <ol className="breadcrumb">
          <li className="breadcrumb-item">
            <Link to="/">Shop</Link>
          </li>
          <li className="breadcrumb-item">
            <Link to={`/categories/${item.categoryId}`}>{item.categoryName}</Link>
          </li>
          <li className="breadcrumb-item active">{item.name}</li>
        </ol>
      </nav>

      <div className="card shadow-sm">
        <div className="row g-0">
          <div className="col-md-5">
            <ProductThumb categoryName={item.categoryName} large />
          </div>
          <div className="col-md-7">
            <div className="card-body p-4">
              <div className="d-flex gap-2 mb-2">
                <span className="badge text-bg-light border">{item.categoryName}</span>
                <StockBadge stock={item.stockQuantity} />
              </div>
              <h1 className="h2">{item.name}</h1>
              <p className="display-6 fw-semibold my-3">{formatPrice(item.price)}</p>
              <p className="text-secondary" style={{ whiteSpace: 'pre-line' }}>
                {item.description || 'No description.'}
              </p>

              <div className="d-flex align-items-center gap-2 mt-4">
                <input
                  type="number"
                  className="form-control"
                  style={{ width: 100 }}
                  min={1}
                  max={100}
                  value={quantity}
                  onChange={(event) => setQuantity(Number(event.target.value))}
                  aria-label="Quantity"
                />
                <AddToCartButton product={item} quantity={quantity} className="btn btn-primary" />
                {isAdmin && (
                  <Link to={`/admin/products?edit=${item.id}`} className="btn btn-outline-secondary">
                    <i className="bi bi-pencil me-1" />
                    Edit
                  </Link>
                )}
              </div>
              <p className="small text-secondary mt-3 mb-0">Product id: {item.id}</p>
            </div>
          </div>
        </div>
      </div>
    </>
  )
}
