import axios from 'axios'
import { ElMessage } from 'element-plus'
import { getToken, clearToken } from '@/utils/token'
import router from '@/router'
import type { RequestAdapter } from './adapter'
import type { RequestConfig } from './types/common'

export class AxiosAdapter implements RequestAdapter {
  private client = axios.create({ timeout: 30000 })

  async request<TResponse>(config: RequestConfig): Promise<TResponse> {
    try {
      const token = getToken()
      const response = await this.client.request<TResponse>({
        url: config.url,
        method: config.method,
        data: config.data,
        params: config.method === 'GET' ? config.params : undefined,
        headers: token ? { Authorization: `Bearer ${token}` } : {},
      })
      return response.data
    } catch (error: unknown) {
      const status = (error as { response?: { status?: number } })?.response?.status
      const message = (error as { response?: { data?: { message?: string } } })?.response?.data?.message
        || (error as Error)?.message

      if (status === 401) {
        clearToken()
        router.push('/login')
        ElMessage.error('登录已过期')
      } else if (status === 403) {
        ElMessage.error('没有操作权限')
      } else {
        ElMessage.error(message || '请求失败')
      }

      throw error
    }
  }
}
