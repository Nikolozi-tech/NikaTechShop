import { createContext, useCallback, useContext, useEffect, useState, type ReactNode } from 'react'
import { cartApi } from '../api/endpoints'
import type { CartResponse } from '../api/types'
import { useAuth } from '../auth/AuthContext'
import { showError, showToast } from '../components/toastStore'

interface CartContextValue {
  cart: CartResponse | null
  itemCount: number
  loading: boolean
  reload: () => Promise<void>
  add: (productId: number, quantity: number) => Promise<boolean>
  update: (productId: number, quantity: number) => Promise<void>
  remove: (productId: number) => Promise<void>
}

const CartContext = createContext<CartContextValue | null>(null)

// Keeps the cart in one place, so the navbar badge and the cart page agree.
// Every cart endpoint returns the whole cart, so we just store the answer.
export function CartProvider({ children }: { children: ReactNode }) {
  const { session } = useAuth()
  const [cart, setCart] = useState<CartResponse | null>(null)
  const [loading, setLoading] = useState(false)
  const userEmail = session?.email

  const reload = useCallback(async () => {
    if (!userEmail) {
      setCart(null)
      return
    }
    setLoading(true)
    try {
      setCart((await cartApi.get()).data)
    } catch (error) {
      showError(error)
    } finally {
      setLoading(false)
    }
  }, [userEmail])

  // Load the cart after login, clear it after logout.
  useEffect(() => {
    void reload()
  }, [reload])

  const value: CartContextValue = {
    cart,
    itemCount: cart?.items.reduce((sum, item) => sum + item.quantity, 0) ?? 0,
    loading,
    reload,
    async add(productId, quantity) {
      try {
        const result = await cartApi.add(productId, quantity)
        setCart(result.data)
        showToast('success', result.message)
        return true
      } catch (error) {
        showError(error)
        return false
      }
    },
    async update(productId, quantity) {
      try {
        setCart((await cartApi.update(productId, quantity)).data)
      } catch (error) {
        showError(error)
      }
    },
    async remove(productId) {
      try {
        const result = await cartApi.remove(productId)
        setCart(result.data)
        showToast('success', result.message)
      } catch (error) {
        showError(error)
      }
    },
  }

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>
}

export function useCart(): CartContextValue {
  const context = useContext(CartContext)
  if (!context) throw new Error('useCart must be used inside <CartProvider>.')
  return context
}
