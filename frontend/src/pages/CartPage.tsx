import { useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { ordersApi } from '../api/endpoints'
import { useCart } from '../cart/CartContext'
import { EmptyState, Loading } from '../components/common'
import { showError, showToast } from '../components/toastStore'
import { formatPrice } from '../utils/format'

// GET/PUT/DELETE /api/cart, and POST /api/orders to turn the cart into an order.
export function CartPage() {
  const { cart, loading, update, remove, reload } = useCart()
  const navigate = useNavigate()
  const [ordering, setOrdering] = useState(false)

  const onPlaceOrder = async () => {
    setOrdering(true)
    try {
      const result = await ordersApi.create()
      showToast('success', result.message)
      await reload() // the backend empties the cart after an order
      navigate(`/orders/${result.data.orderId}`)
    } catch (error) {
      showError(error)
    } finally {
      setOrdering(false)
    }
  }

  if (!cart && loading) return <Loading text="Loading your cart..." />

  return (
    <>
      <h1 className="h3 mb-4">
        <i className="bi bi-cart3 me-2" />
        Your cart
      </h1>

      {!cart || cart.items.length === 0 ? (
        <EmptyState icon="bi-cart-x" title="Your cart is empty">
          <Link to="/" className="btn btn-primary">
            Go shopping
          </Link>
        </EmptyState>
      ) : (
        <div className="row g-4">
          <div className="col-lg-8">
            <div className="card shadow-sm">
              <div className="table-responsive">
                <table className="table align-middle mb-0">
                  <thead className="table-light">
                    <tr>
                      <th>Product</th>
                      <th className="text-end">Price</th>
                      <th className="text-center">Quantity</th>
                      <th className="text-end">Total</th>
                      <th />
                    </tr>
                  </thead>
                  <tbody>
                    {cart.items.map((item) => (
                      <tr key={item.productId}>
                        <td>
                          <Link to={`/products/${item.productId}`} className="fw-semibold text-decoration-none">
                            {item.productName}
                          </Link>
                        </td>
                        <td className="text-end text-nowrap">{formatPrice(item.price)}</td>
                        <td className="text-center">
                          <div className="btn-group btn-group-sm" role="group" aria-label="Quantity">
                            <button
                              type="button"
                              className="btn btn-outline-secondary"
                              onClick={() => update(item.productId, item.quantity - 1)}
                              disabled={item.quantity <= 1}
                              aria-label="Decrease"
                            >
                              <i className="bi bi-dash" />
                            </button>
                            <span className="btn btn-outline-secondary disabled px-3 text-body">{item.quantity}</span>
                            <button
                              type="button"
                              className="btn btn-outline-secondary"
                              onClick={() => update(item.productId, item.quantity + 1)}
                              aria-label="Increase"
                            >
                              <i className="bi bi-plus" />
                            </button>
                          </div>
                        </td>
                        <td className="text-end text-nowrap fw-semibold">{formatPrice(item.totalPrice)}</td>
                        <td className="text-end">
                          <button
                            type="button"
                            className="btn btn-sm btn-outline-danger"
                            onClick={() => remove(item.productId)}
                            aria-label={`Remove ${item.productName}`}
                          >
                            <i className="bi bi-trash" />
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          <div className="col-lg-4">
            <div className="card shadow-sm">
              <div className="card-body">
                <h2 className="h5">Summary</h2>
                <div className="d-flex justify-content-between">
                  <span className="text-secondary">Items</span>
                  <span>{cart.items.reduce((sum, item) => sum + item.quantity, 0)}</span>
                </div>
                <hr />
                <div className="d-flex justify-content-between fs-5 fw-semibold mb-3">
                  <span>Total</span>
                  <span>{formatPrice(cart.totalAmount)}</span>
                </div>
                <button type="button" className="btn btn-success w-100" onClick={onPlaceOrder} disabled={ordering}>
                  {ordering && <span className="spinner-border spinner-border-sm me-2" />}
                  <i className="bi bi-bag-check me-1" />
                  Place order
                </button>
                <p className="small text-secondary mt-2 mb-0">
                  The API checks the stock again, saves the order, lowers the stock and empties the cart.
                </p>
              </div>
            </div>
          </div>
        </div>
      )}
    </>
  )
}
