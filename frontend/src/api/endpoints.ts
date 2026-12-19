import { apiRequest, toQueryString } from './client'
import type {
  AuthResponse,
  CartResponse,
  CategoryRequest,
  CategoryResponse,
  LoginRequest,
  OrderResponse,
  PagedResult,
  ProductQuery,
  ProductRequest,
  ProductResponse,
  RegisterRequest,
  Role,
  UserResponse,
} from './types'

// One function per backend endpoint, grouped like the controllers.

export const authApi = {
  register: (request: RegisterRequest) =>
    apiRequest<AuthResponse>('POST', '/api/auth/register', request),
  login: (request: LoginRequest) => apiRequest<AuthResponse>('POST', '/api/auth/login', request),
  me: () => apiRequest<UserResponse>('GET', '/api/auth/me'),
}

export const productsApi = {
  list: (query: ProductQuery) =>
    apiRequest<PagedResult<ProductResponse>>('GET', `/api/products${toQueryString(query)}`),
  get: (id: number) => apiRequest<ProductResponse>('GET', `/api/products/${id}`),
  create: (request: ProductRequest) => apiRequest<ProductResponse>('POST', '/api/products', request),
  update: (id: number, request: ProductRequest) =>
    apiRequest<ProductResponse>('PUT', `/api/products/${id}`, request),
  remove: (id: number) => apiRequest<null>('DELETE', `/api/products/${id}`),
}

export const categoriesApi = {
  list: () => apiRequest<CategoryResponse[]>('GET', '/api/categories'),
  get: (id: number) => apiRequest<CategoryResponse>('GET', `/api/categories/${id}`),
  products: (id: number, query: ProductQuery) =>
    apiRequest<PagedResult<ProductResponse>>(
      'GET',
      `/api/categories/${id}/products${toQueryString(query)}`,
    ),
  create: (request: CategoryRequest) =>
    apiRequest<CategoryResponse>('POST', '/api/categories', request),
  update: (id: number, request: CategoryRequest) =>
    apiRequest<CategoryResponse>('PUT', `/api/categories/${id}`, request),
  remove: (id: number) => apiRequest<null>('DELETE', `/api/categories/${id}`),
}

export const cartApi = {
  get: () => apiRequest<CartResponse>('GET', '/api/cart'),
  add: (productId: number, quantity: number) =>
    apiRequest<CartResponse>('POST', '/api/cart', { productId, quantity }),
  update: (productId: number, quantity: number) =>
    apiRequest<CartResponse>('PUT', `/api/cart/${productId}`, { quantity }),
  remove: (productId: number) => apiRequest<CartResponse>('DELETE', `/api/cart/${productId}`),
}

export const ordersApi = {
  create: () => apiRequest<OrderResponse>('POST', '/api/orders'),
  mine: () => apiRequest<OrderResponse[]>('GET', '/api/orders/my'),
  get: (id: number) => apiRequest<OrderResponse>('GET', `/api/orders/${id}`),
}

export const usersApi = {
  list: () => apiRequest<UserResponse[]>('GET', '/api/users'),
  updateRole: (id: number, role: Role) =>
    apiRequest<UserResponse>('PUT', `/api/users/${id}/role`, { role }),
}
