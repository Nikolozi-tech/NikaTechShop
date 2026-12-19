import { NavLink, Outlet } from 'react-router'

const tabs = [
  { to: '/admin/products', icon: 'bi-box-seam', label: 'Products' },
  { to: '/admin/categories', icon: 'bi-tags', label: 'Categories' },
  { to: '/admin/users', icon: 'bi-people', label: 'Users' },
]

export function AdminLayout() {
  return (
    <>
      <div className="d-flex align-items-center gap-2 mb-3">
        <i className="bi bi-shield-lock fs-3 text-danger" />
        <div>
          <h1 className="h3 mb-0">Admin panel</h1>
          <small className="text-secondary">These endpoints need a token with the Admin role.</small>
        </div>
      </div>
      <ul className="nav nav-tabs mb-4">
        {tabs.map((tab) => (
          <li className="nav-item" key={tab.to}>
            <NavLink to={tab.to} className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}>
              <i className={`bi ${tab.icon} me-1`} />
              {tab.label}
            </NavLink>
          </li>
        ))}
      </ul>
      <Outlet />
    </>
  )
}
