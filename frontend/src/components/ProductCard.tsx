import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import type { ProductResponse } from '../api/types'
import { useAuth } from '../auth/AuthContext'
import { useCart } from '../cart/CartContext'
import { categoryIcon, formatPrice } from '../utils/format'
import { StockBadge } from './common'

export function ProductThumb({ categoryName, large = false }: { categoryName: string; large?: boolean }) {
  return (
    <div className={`product-thumb${large ? ' product-thumb-lg' : ''}`}>
      <i className={`bi ${categoryIcon(categoryName)}`} />
    </div>
  )
}

// "Add to cart" for a product. Logged-out visitors are sent to the login page first.
export function AddToCartButton({
  product,
  quantity = 1,
  className = 'btn btn-primary btn-sm',
}: {
  product: ProductResponse
  quantity?: number
  className?: string
}) {
  const { session } = useAuth()
  const { add } = useCart()
  const navigate = useNavigate()
  const location = useLocation()
  const [busy, setBusy] = useState(false)

  const onClick = async () => {
    if (!session) {
      navigate('/login', { state: { from: location.pathname + location.search } })
      return
    }
    setBusy(true)
    await add(product.id, quantity)
    setBusy(false)
  }

  return (
    <button type="button" className={className} onClick={onClick} disabled={busy || product.stockQuantity <= 0}>
      {busy ? <span className="spinner-border spinner-border-sm me-1" /> : <i className="bi bi-cart-plus me-1" />}
      Add to cart
    </button>
  )
}

export function ProductCard({ product }: { product: ProductResponse }) {
  return (
    <div className="card h-100 shadow-sm product-card">
      <Link to={`/products/${product.id}`} className="text-decoration-none">
        <ProductThumb categoryName={product.categoryName} />
      </Link>
      <div className="card-body d-flex flex-column">
        <div className="d-flex justify-content-between align-items-start gap-2 mb-1">
          <Link to={`/categories/${product.categoryId}`} className="badge text-bg-light text-decoration-none border">
            {product.categoryName}
          </Link>
          <StockBadge stock={product.stockQuantity} />
        </div>
        <h5 className="card-title h6 mt-2">
          <Link to={`/products/${product.id}`} className="text-body text-decoration-none">
            {product.name}
          </Link>
        </h5>
        <p className="card-text small text-secondary line-clamp-2 flex-grow-1">
          {product.description || 'No description.'}
        </p>
        <div className="d-flex justify-content-between align-items-center mt-2">
          <span className="fs-5 fw-semibold">{formatPrice(product.price)}</span>
          <AddToCartButton product={product} />
        </div>
      </div>
    </div>
  )
}
