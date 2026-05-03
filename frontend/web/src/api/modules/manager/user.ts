/**
 * User API module — Strategy Factory Pattern
 *
 * Enum → Types → IUserApi → RealUserApi → MockUserApi → createUserApi → export
 */
import { request } from '@/api/request'
import type { PaginationParams, PaginatedResponse } from '@/api/types/common'
import { MOCK_ENABLED } from '@/config'
import { mockUserList } from '@/mock/data/manager/user'

// ─── Enum ────────────────────────────────────────────────────────────

/** User-specific operation codes */
export enum UserResultEnum {
  Created = 0,
  Updated = 0,
  Deleted = 0,
  PasswordReset = 0,
}

// ─── Types ───────────────────────────────────────────────────────────

export interface UserQueryParams extends PaginationParams {
  user_name?: string
  status?: number
  dept_id?: number
}

export interface UserItem {
  id: number
  user_name: string
  nick_name: string
  email: string
  phone: string
  avatar: string
  dept_id: number
  status: number
  created_time: string
  remark: string
  roles?: Array<{ id: number; role_name: string; role_key: string }>
}

export interface UserCreateParams {
  user_name: string
  nick_name: string
  password: string
  email?: string
  phone?: string
  dept_id?: number
  status?: number
  remark?: string
  role_ids?: number[]
}

export interface UserUpdateParams {
  id: number
  nick_name?: string
  email?: string
  phone?: string
  dept_id?: number
  status?: number
  remark?: string
  role_ids?: number[]
}

// ─── Interface ───────────────────────────────────────────────────────

export interface IUserApi {
  getList(params: UserQueryParams): Promise<PaginatedResponse<UserItem>>
  getById(id: number): Promise<UserItem>
  create(params: UserCreateParams): Promise<void>
  update(params: UserUpdateParams): Promise<void>
  remove(id: number): Promise<void>
  resetPassword(user_id: number, password: string): Promise<void>
  assignRoles(id: number, role_ids: number[]): Promise<void>
}

// ─── Real (HTTP) ─────────────────────────────────────────────────────

class RealUserApi implements IUserApi {
  async getList(params: UserQueryParams): Promise<PaginatedResponse<UserItem>> {
    return request<PaginatedResponse<UserItem>>({
      url: '/api/manager/user/list',
      method: 'GET',
      params,
    })
  }

  async getById(id: number): Promise<UserItem> {
    return request<UserItem>({
      url: `/api/manager/user/${id}`,
      method: 'GET',
    })
  }

  async create(params: UserCreateParams): Promise<void> {
    await request<void>({
      url: '/api/manager/user/create',
      method: 'POST',
      data: params,
    })
  }

  async update(params: UserUpdateParams): Promise<void> {
    await request<void>({
      url: '/api/manager/user/update',
      method: 'POST',
      data: params,
    })
  }

  async remove(id: number): Promise<void> {
    await request<void>({
      url: `/api/manager/user/delete/${id}`,
      method: 'POST',
    })
  }

  async resetPassword(user_id: number, password: string): Promise<void> {
    await request<void>({
      url: '/api/manager/user/reset-password',
      method: 'POST',
      data: { user_id, password },
    })
  }

  async assignRoles(id: number, role_ids: number[]): Promise<void> {
    await request<void>({
      url: `/api/manager/user/${id}/roles`,
      method: 'POST',
      data: { role_ids },
    })
  }
}

// ─── Mock ────────────────────────────────────────────────────────────

class MockUserApi implements IUserApi {
  async getList(params: UserQueryParams): Promise<PaginatedResponse<UserItem>> {
    let filtered = [...mockUserList]

    if (params.user_name) {
      filtered = filtered.filter((u) => u.user_name.includes(params.user_name!))
    }
    if (params.status !== undefined) {
      filtered = filtered.filter((u) => u.status === params.status)
    }
    if (params.dept_id !== undefined) {
      filtered = filtered.filter((u) => u.dept_id === params.dept_id)
    }

    const start = (params.page_index - 1) * params.page_size
    const end = start + params.page_size
    const list = filtered.slice(start, end)

    return { list, total: filtered.length }
  }

  async getById(id: number): Promise<UserItem> {
    const user = mockUserList.find((u) => u.id === id)
    if (!user) throw new Error(`User not found: ${id}`)
    return user
  }

  async create(_params: UserCreateParams): Promise<void> {
    // no-op in mock
  }

  async update(_params: UserUpdateParams): Promise<void> {
    // no-op in mock
  }

  async remove(_id: number): Promise<void> {
    // no-op in mock
  }

  async resetPassword(_user_id: number, _password: string): Promise<void> {
    // no-op in mock
  }

  async assignRoles(_id: number, _role_ids: number[]): Promise<void> {
    // no-op in mock
  }
}

// ─── Factory ─────────────────────────────────────────────────────────

export function createUserApi(): IUserApi {
  return MOCK_ENABLED ? new MockUserApi() : new RealUserApi()
}

// ─── Module instance ─────────────────────────────────────────────────

export const userApi = createUserApi()
