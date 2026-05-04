import axios from 'axios'
import { ElMessage } from 'element-plus'
import { getToken, getRefreshToken, setToken, setRefreshToken, clearToken } from '@/utils/token'
import { API_BASE_URL } from '@/config'
import router from '@/router'
import type { RequestAdapter } from './adapter'
import type { RequestConfig } from './types/common'

export class AxiosAdapter implements RequestAdapter {
  private client = axios.create({ baseURL: API_BASE_URL, timeout: 30000 })
  private isRefreshing = false
  private pendingRequests: Array<{ resolve: (token: string) => void; reject: (error: unknown) => void }> = []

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
        return this.handleTokenExpired<TResponse>(config, error)
      } else if (status === 403) {
        ElMessage.error('没有操作权限')
      } else {
        ElMessage.error(message || '请求失败')
      }

      throw error
    }
  }

  private async handleTokenExpired<TResponse>(config: RequestConfig, originalError: unknown): Promise<TResponse> {
    const refreshToken = getRefreshToken()
    if (!refreshToken) {
      clearToken()
      router.push('/login')
      ElMessage.error('登录已过期')
      throw originalError
    }

    if (this.isRefreshing) {
      return new Promise<TResponse>((resolve, reject) => {
        this.pendingRequests.push({
          resolve: () => { this.request<TResponse>(config).then(resolve).catch(reject) },
          reject,
        })
      })
    }

    this.isRefreshing = true
    try {
      const response = await this.client.post<{ access_token: string; refresh_token: string }>(
        '/api/manager/auth/refresh',
        { refresh_token: refreshToken },
      )
      setToken(response.data.access_token)
      setRefreshToken(response.data.refresh_token)
      this.pendingRequests.forEach(({ resolve }) => resolve(response.data.access_token))
      this.pendingRequests.length = 0
      return this.request<TResponse>(config)
    } catch {
      this.pendingRequests.forEach(({ reject }) => reject(originalError))
      this.pendingRequests.length = 0
      clearToken()
      router.push('/login')
      ElMessage.error('登录已过期')
      throw originalError
    } finally {
      this.isRefreshing = false
    }
  }
}
