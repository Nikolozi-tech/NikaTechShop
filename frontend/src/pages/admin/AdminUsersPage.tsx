import { useState } from 'react'
import { usersApi } from '../../api/endpoints'
import type { Role, UserResponse } from '../../api/types'
import { useAuth } from '../../auth/AuthContext'
import { ErrorAlert, Loading, RoleBadge } from '../../components/common'
import { showError, showToast } from '../../components/toastStore'
import { formatDate } from '../../utils/format'
import { useAsync } from '../../utils/useAsync'

const ROLES: Role[] = ['Customer', 'Admin']

// GET /api/users and PUT /api/users/{id}/role.
// Your own row is not disabled on purpose: try it and the API answers
// "You cannot change your own role."
export function AdminUsersPage() {
  const { session } = useAuth()
  const users = useAsync(() => usersApi.list().then((result) => result.data), [])
  const [savingId, setSavingId] = useState<number | null>(null)

  const onRoleChange = async (user: UserResponse, role: Role) => {
    setSavingId(user.id)
    try {
      const result = await usersApi.updateRole(user.id, role)
      showToast('success', `${result.message} ${user.email} is now ${result.data.role}.`)
      users.reload()
    } catch (error) {
      showError(error)
    } finally {
      setSavingId(null)
    }
  }

  if (users.loading && !users.data) return <Loading />
  if (users.error !== null) return <ErrorAlert error={users.error} onRetry={users.reload} />

  return (
    <>
      <div className="card shadow-sm">
        <div className="table-responsive">
          <table className="table align-middle mb-0">
            <thead className="table-light">
              <tr>
                <th>Id</th>
                <th>Name</th>
                <th>Email</th>
                <th>Registered</th>
                <th>Role</th>
                <th style={{ width: 170 }}>Change role</th>
              </tr>
            </thead>
            <tbody>
              {users.data?.map((user) => {
                const isMe = user.email === session?.email
                return (
                  <tr key={user.id}>
                    <td className="text-secondary">{user.id}</td>
                    <td>
                      {user.fullName}
                      {isMe && <span className="badge text-bg-info ms-2">you</span>}
                    </td>
                    <td>{user.email}</td>
                    <td className="text-nowrap">{formatDate(user.createdAt)}</td>
                    <td>
                      <RoleBadge role={user.role} />
                    </td>
                    <td>
                      <select
                        className="form-select form-select-sm"
                        value={user.role}
                        disabled={savingId === user.id}
                        onChange={(event) => onRoleChange(user, event.target.value as Role)}
                        aria-label={`Role of ${user.email}`}
                      >
                        {ROLES.map((role) => (
                          <option key={role} value={role}>
                            {role}
                          </option>
                        ))}
                      </select>
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      </div>
      <p className="small text-secondary mt-3">
        A user whose role changed keeps the old role in their current token until it is refreshed or they log in again.
      </p>
    </>
  )
}
