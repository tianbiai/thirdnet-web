/**
 * Auth API module — Strategy Factory Pattern
 *
 * Enum → Types → IAuthApi → RealAuthApi → MockAuthApi → createAuthApi → export
 */
import { request } from '@/api/request'
import { MOCK_ENABLED } from '@/config'
import { mockCurrentUser } from '@/mock/data/manager/auth'

// ─── Enum ────────────────────────────────────────────────────────────

/** Auth-specific result codes (if needed downstream) */
export enum AuthResultEnum {
  Success = 0,
  InvalidCredentials = 1,
  AccountLocked = 2,
  TokenExpired = 3,
}

// ─── Types ───────────────────────────────────────────────────────────

export interface LoginParams {
  user_name: string
  password: string
}

export interface TokenResponse {
  access_token: string
  refresh_token: string
}

export interface MenuViewItem {
  id: number
  parent_id: number
  menu_name: string
  menu_type: number
  path: string
  component: string
  permission: string
  icon: string
  order_num: number
  visible: number
  status: number
  children?: MenuViewItem[]
}

export interface CurrentUserResponse {
  user_name: string
  nick_name: string
  avatar: string
  dept_id: number
  roles: string[]
  permissions: string[]
  menus: MenuViewItem[]
}

// ─── Interface ───────────────────────────────────────────────────────

export interface IAuthApi {
  login(params: LoginParams): Promise<TokenResponse>
  refreshToken(refresh_token: string): Promise<TokenResponse>
  getCurrentUser(): Promise<CurrentUserResponse>
  logout(): Promise<void>
}

// ─── Real (HTTP) ─────────────────────────────────────────────────────

class RealAuthApi implements IAuthApi {
  async login(params: LoginParams): Promise<TokenResponse> {
    return request<TokenResponse>({
      url: '/api/manager/auth/login',
      method: 'POST',
      data: params,
    })
  }

  async refreshToken(refresh_token: string): Promise<TokenResponse> {
    return request<TokenResponse>({
      url: '/api/manager/auth/refresh',
      method: 'POST',
      data: { refresh_token },
    })
  }

  async getCurrentUser(): Promise<CurrentUserResponse> {
    return request<CurrentUserResponse>({
      url: '/api/manager/auth/info',
      method: 'GET',
    })
  }

  async logout(): Promise<void> {
    await request<void>({
      url: '/api/manager/auth/logout',
      method: 'POST',
    })
  }
}

// ─── Mock ────────────────────────────────────────────────────────────

class MockAuthApi implements IAuthApi {
  async login(_params: LoginParams): Promise<TokenResponse> {
    return {
      access_token: 'mock-access-token-xxxxx',
      refresh_token: 'mock-refresh-token-xxxxx',
    }
  }

  async refreshToken(_refresh_token: string): Promise<TokenResponse> {
    return {
      access_token: 'mock-access-token-renewed',
      refresh_token: 'mock-refresh-token-renewed',
    }
  }

  async getCurrentUser(): Promise<CurrentUserResponse> {
    return mockCurrentUser
  }

  async logout(): Promise<void> {
    // no-op in mock
  }
}

// ─── Factory ─────────────────────────────────────────────────────────

export function createAuthApi(): IAuthApi {
  return MOCK_ENABLED ? new MockAuthApi() : new RealAuthApi()
}

// ─── Module instance ─────────────────────────────────────────────────

export const authApi = createAuthApi()
