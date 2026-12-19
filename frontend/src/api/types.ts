// TypeScript copies of the backend DTOs (NikaTechShop/DTO).
// ASP.NET Core writes JSON in camelCase, so `FullName` arrives as `fullName`.

export type Role = 'Admin' | 'Customer'

export type OrderStatus = 'Pending' | 'Paid' | 'Shipped' | 'Delivered' | 'Cancelled'

// Every endpoint answers with this envelope (DTO/Common/ApiResponse.cs).
export interface ApiResponse<T> {
  success: boolean
  message: string
  data: T | null
  // Validation errors grouped by field, e.g. { "Password": ["..."] }
  errors?: Record<string, string[]>
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

// ---- Auth ----

export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  fullName: string
  email: string
  password: string
}

export interface AuthResponse {
  token: string
  refreshToken: string
  expiresAt: string
  fullName: string
  email: string
  role: Role
}

export interface UserResponse {
  id: number
  fullName: string
  email: string
  role: Role
  createdAt: string
}

// ---- Catalog ----

export interface CategoryResponse {
  id: number
  name: string
}

export interface CategoryRequest {
  name: string
}

export interface ProductResponse {
  id: number
  name: string
  description: string
  price: number
  stockQuantity: number
  categoryId: number
  categoryName: string
}

export interface ProductRequest {
  name: string
  description: string
  price: number
  stockQuantity: number
  categoryId: number
}

// Query string of GET /api/products (DTO/Products/ProductQueryParameters.cs)
export interface ProductQuery {
  search?: string
  categoryId?: number
  minPrice?: number
  maxPrice?: number
  page?: number
  pageSize?: number
}

// ---- Cart and orders ----

export interface CartItemResponse {
  productId: number
  productName: string
  price: number
  quantity: number
  totalPrice: number
}

export interface CartResponse {
  cartId: number
  items: CartItemResponse[]
  totalAmount: number
}

export interface OrderItemResponse {
  productId: number
  productName: string
  unitPrice: number
  quantity: number
  totalPrice: number
}

export interface OrderResponse {
  orderId: number
  totalAmount: number
  status: OrderStatus
  createdAt: string
  items: OrderItemResponse[]
}
