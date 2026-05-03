import type { RequestConfig } from './types/common'

export interface RequestAdapter {
  request<TResponse>(config: RequestConfig): Promise<TResponse>
}
