import { useEffect, useState } from 'react'
import { Link, NavLink, Outlet, ScrollRestoration, useLocation, useNavigate } from 'react-router'
import { useAuth } from '../auth/AuthContext'
import { useCart } from '../cart/CartContext'
import { ApiActivityPanel, useActivityErrorCount } from './ApiActivity'
import { Toasts } from './Toasts'
import { showToast } from './toastStore'

export function Layout() {
  const [activityOpen, setActivityOpen] = useState(false)

  return (
    <div className="d-flex flex-column min-vh-100">
      <Navbar onOpenActivity={() => setActivityOpen(true)} />
      <main className="container py-4 flex-grow-1">
        <Outlet />
      </main>
      <Footer />
      <ApiActivityPanel open={activityOpen} onClose={() => setActivityOpen(false)} />
      <Toasts />
      <ScrollRestoration />
    </div>
  )
}

function Navbar({ onOpenActivity }: { onOpenActivity: () => void }) {
  const { session, isAdmin, logout } = useAuth()
  const { itemCount } = useCart()
  const errorCount = useActivityErrorCount()
  const navigate = useNavigate()
  const location = useLocation()
  const [expanded, setExpanded] = useState(false)

  // Close the mobile menu after moving to another page.
  useEffect(() => setExpanded(false), [location.pathname])

  const onLogout = () => {
    logout()
    showToast('info', 'You are logged out.')
    navigate('/')
  }

  const navClass = ({ isActive }: { isActive: boolean }) => `nav-link${isActive ? ' active' : ''}`

  return (
    <nav className="navbar navbar-expand-lg navbar-dark bg-dark sticky-top shadow-sm">
      <div className="container">
        <Link to="/" className="navbar-brand fw-bold">
          <i className="bi bi-cpu-fill text-primary me-2" />
          NikaTechShop
        </Link>
        <button
          className="navbar-toggler"
          type="button"
          aria-label="Toggle navigation"
          aria-expanded={expanded}
          onClick={() => setExpanded((value) => !value)}
        >
          <span className="navbar-toggler-icon" />
        </button>

        <div className={`collapse navbar-collapse${expanded ? ' show' : ''}`}>
          <ul className="navbar-nav me-auto">
            <li className="nav-item">
              <NavLink to="/" end className={navClass}>
                Shop
              </NavLink>
            </li>
            {session && (
              <li className="nav-item">
                <NavLink to="/orders" className={navClass}>
                  My orders
                </NavLink>
              </li>
            )}
            {isAdmin && (
              <li className="nav-item">
                <NavLink to="/admin" className={navClass}>
                  <i className="bi bi-shield-lock me-1" />
                  Admin
                </NavLink>
              </li>
            )}
          </ul>

          <div className="d-flex flex-column flex-lg-row align-items-lg-center gap-2">
            <button type="button" className="btn btn-outline-light btn-sm position-relative" onClick={onOpenActivity}>
              <i className="bi bi-activity me-1" />
              API log
              {errorCount > 0 && (
                <span className="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-danger">
                  {errorCount}
                </span>
              )}
            </button>

            {session ? (
              <>
                <Link to="/cart" className="btn btn-primary btn-sm position-relative">
                  <i className="bi bi-cart3 me-1" />
                  Cart
                  {itemCount > 0 && (
                    <span className="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-warning text-dark">
                      {itemCount}
                    </span>
                  )}
                </Link>
                <Link to="/profile" className="btn btn-link btn-sm text-light text-decoration-none">
                  <i className="bi bi-person-circle me-1" />
                  {session.fullName}
                </Link>
                <button type="button" className="btn btn-outline-light btn-sm" onClick={onLogout}>
                  Log out
                </button>
              </>
            ) : (
              <>
                <Link to="/login" className="btn btn-outline-light btn-sm">
                  Log in
                </Link>
                <Link to="/register" className="btn btn-primary btn-sm">
                  Register
                </Link>
              </>
            )}
          </div>
        </div>
      </div>
    </nav>
  )
}

type Health = 'checking' | 'healthy' | 'unhealthy' | 'down'

// Polls GET /health (the same endpoint Docker and CI use) every 30 seconds.
function useApiHealth(): Health {
  const [health, setHealth] = useState<Health>('checking')

  useEffect(() => {
    const check = async () => {
      try {
        const response = await fetch('/health')
        const text = await response.text()
        setHealth(response.ok && text === 'Healthy' ? 'healthy' : response.status >= 502 ? 'down' : 'unhealthy')
      } catch {
        setHealth('down')
      }
    }
    void check()
    const timer = setInterval(check, 30_000)
    return () => clearInterval(timer)
  }, [])

  return health
}

const healthLabels: Record<Health, [string, string]> = {
  checking: ['secondary', 'Checking API...'],
  healthy: ['success', 'API healthy (database reachable)'],
  unhealthy: ['warning', 'API is up, but the database check fails'],
  down: ['danger', 'API not reachable'],
}

function Footer() {
  const health = useApiHealth()
  const [color, label] = healthLabels[health]

  return (
    <footer className="border-top bg-white py-3 mt-auto">
      <div className="container d-flex flex-wrap justify-content-between align-items-center gap-2 small text-secondary">
        <span>
          <i className={`bi bi-circle-fill text-${color} me-2`} />
          {label}
        </span>
        <span className="d-flex gap-3">
          <a href="/health" target="_blank" rel="noreferrer">
            /health
          </a>
          <a href="/swagger" target="_blank" rel="noreferrer">
            Swagger
          </a>
          <span>NikaTechShop · learning project</span>
        </span>
      </div>
    </footer>
  )
}
