/** 端点标识 */
type Endpoint = 'manager' | 'app'

/** 分页参数 */
interface PaginationParams {
  page_index: number
  page_size: number
}

/** 分页响应 */
interface PaginatedResponse<T> {
  total: number
  list: T[]
}

/** 请求配置 */
interface RequestConfig<TData = unknown> {
  url: string
  method: 'GET' | 'POST'
  data?: TData
  params?: Record<string, unknown>
  endpoint?: Endpoint
}

/** API 错误 */
interface ApiError {
  status: number
  message: string
}

export type { Endpoint, PaginationParams, PaginatedResponse, RequestConfig, ApiError }
