import { Link, useParams } from 'react-router'
import { ordersApi } from '../api/endpoints'
import { EmptyState, ErrorAlert, Loading, OrderStatusBadge } from '../components/common'
import { formatDate, formatPrice } from '../utils/format'
import { useAsync } from '../utils/useAsync'

// GET /api/orders/my
export function OrdersPage() {
  const orders = useAsync(() => ordersApi.mine().then((result) => result.data), [])

  return (
    <>
      <h1 className="h3 mb-4">
        <i className="bi bi-receipt me-2" />
        My orders
      </h1>
      {orders.loading && <Loading />}
      {orders.error !== null && <ErrorAlert error={orders.error} onRetry={orders.reload} />}
      {orders.data?.length === 0 && (
        <EmptyState icon="bi-bag" title="No orders yet">
          <Link to="/" className="btn btn-primary">
            Go shopping
          </Link>
        </EmptyState>
      )}
      {orders.data && orders.data.length > 0 && (
        <div className="card shadow-sm">
          <div className="table-responsive">
            <table className="table table-hover align-middle mb-0">
              <thead className="table-light">
                <tr>
                  <th>Order</th>
                  <th>Date</th>
                  <th>Items</th>
                  <th>Status</th>
                  <th className="text-end">Total</th>
                </tr>
              </thead>
              <tbody>
                {orders.data.map((order) => (
                  <tr key={order.orderId}>
                    <td>
                      <Link to={`/orders/${order.orderId}`} className="fw-semibold text-decoration-none">
                        #{order.orderId}
                      </Link>
                    </td>
                    <td>{formatDate(order.createdAt)}</td>
                    <td>{order.items.reduce((sum, item) => sum + item.quantity, 0)}</td>
                    <td>
                      <OrderStatusBadge status={order.status} />
                    </td>
                    <td className="text-end fw-semibold">{formatPrice(order.totalAmount)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </>
  )
}

// GET /api/orders/{id}: the API only returns orders of the logged-in user.
export function OrderPage() {
  const id = Number(useParams().id)
  const order = useAsync(() => ordersApi.get(id).then((result) => result.data), [id])

  if (order.loading) return <Loading />
  if (order.error !== null || !order.data) {
    return (
      <>
        <ErrorAlert error={order.error} />
        <Link to="/orders">← My orders</Link>
      </>
    )
  }

  const data = order.data
  return (
    <>
      <Link to="/orders" className="text-decoration-none">
        ← My orders
      </Link>
      <div className="card shadow-sm mt-3">
        <div className="card-header d-flex flex-wrap justify-content-between align-items-center gap-2">
          <h1 className="h4 mb-0">Order #{data.orderId}</h1>
          <div className="d-flex align-items-center gap-3">
            <span className="text-secondary">{formatDate(data.createdAt)}</span>
            <OrderStatusBadge status={data.status} />
          </div>
        </div>
        <div className="table-responsive">
          <table className="table align-middle mb-0">
            <thead>
              <tr>
                <th>Product</th>
                <th className="text-end">Unit price</th>
                <th className="text-center">Quantity</th>
                <th className="text-end">Total</th>
              </tr>
            </thead>
            <tbody>
              {data.items.map((item) => (
                <tr key={item.productId}>
                  <td>
                    <Link to={`/products/${item.productId}`} className="text-decoration-none">
                      {item.productName}
                    </Link>
                  </td>
                  <td className="text-end">{formatPrice(item.unitPrice)}</td>
                  <td className="text-center">{item.quantity}</td>
                  <td className="text-end">{formatPrice(item.totalPrice)}</td>
                </tr>
              ))}
            </tbody>
            <tfoot>
              <tr>
                <th colSpan={3} className="text-end">
                  Total
                </th>
                <th className="text-end fs-5">{formatPrice(data.totalAmount)}</th>
              </tr>
            </tfoot>
          </table>
        </div>
        <div className="card-footer small text-secondary">
          The unit price is saved with the order, so later price changes do not change this order.
        </div>
      </div>
    </>
  )
}
