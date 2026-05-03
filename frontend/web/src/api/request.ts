import { AxiosAdapter } from './adapter.web'
import type { RequestAdapter } from './adapter'
import type { RequestConfig } from './types/common'

const adapter: RequestAdapter = new AxiosAdapter()

export function request<TResponse>(config: RequestConfig): Promise<TResponse> {
  return adapter.request<TResponse>(config)
}
