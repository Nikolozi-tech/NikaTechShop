import { Link, Navigate, createBrowserRouter } from 'react-router'
import { RequireAdmin, RequireAuth } from './auth/guards'
import { EmptyState } from './components/common'
import { Layout } from './components/Layout'
import { AdminCategoriesPage } from './pages/admin/AdminCategoriesPage'
import { AdminLayout } from './pages/admin/AdminLayout'
import { AdminProductsPage } from './pages/admin/AdminProductsPage'
import { AdminUsersPage } from './pages/admin/AdminUsersPage'
import { CartPage } from './pages/CartPage'
import { CatalogPage } from './pages/CatalogPage'
import { LoginPage } from './pages/LoginPage'
import { OrderPage, OrdersPage } from './pages/OrdersPage'
import { ProductPage } from './pages/ProductPage'
import { ProfilePage } from './pages/ProfilePage'
import { RegisterPage } from './pages/RegisterPage'

function NotFoundPage() {
  return (
    <EmptyState icon="bi-signpost-split" title="Page not found">
      <Link to="/" className="btn btn-primary">
        Back to the shop
      </Link>
    </EmptyState>
  )
}

export const router = createBrowserRouter([
  {
    element: <Layout />,
    children: [
      // Anyone
      { path: '/', element: <CatalogPage /> },
      { path: '/categories/:categoryId', element: <CatalogPage /> },
      { path: '/products/:id', element: <ProductPage /> },
      { path: '/login', element: <LoginPage /> },
      { path: '/register', element: <RegisterPage /> },

      // Logged-in users
      { path: '/cart', element: <RequireAuth><CartPage /></RequireAuth> },
      { path: '/orders', element: <RequireAuth><OrdersPage /></RequireAuth> },
      { path: '/orders/:id', element: <RequireAuth><OrderPage /></RequireAuth> },
      { path: '/profile', element: <RequireAuth><ProfilePage /></RequireAuth> },

      // Admins
      {
        path: '/admin',
        element: <RequireAdmin><AdminLayout /></RequireAdmin>,
        children: [
          { index: true, element: <Navigate to="/admin/products" replace /> },
          { path: 'products', element: <AdminProductsPage /> },
          { path: 'categories', element: <AdminCategoriesPage /> },
          { path: 'users', element: <AdminUsersPage /> },
        ],
      },

      { path: '*', element: <NotFoundPage /> },
    ],
  },
])
