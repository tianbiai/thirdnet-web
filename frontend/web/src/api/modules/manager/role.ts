/**
 * Role API module — Strategy Factory Pattern
 *
 * Enum → Types → IRoleApi → RealRoleApi → MockRoleApi → createRoleApi → export
 */
import { request } from '@/api/request'
import type { PaginationParams, PaginatedResponse } from '@/api/types/common'
import { MOCK_ENABLED } from '@/config'
import { mockRoleList, mockRoleOptions } from '@/mock/data/manager/role'

// ─── Enum ────────────────────────────────────────────────────────────

/** Role-specific operation codes */
export enum RoleResultEnum {
  Created = 0,
  Updated = 0,
  Deleted = 0,
}

// ─── Types ───────────────────────────────────────────────────────────

export interface RoleQueryParams extends PaginationParams {
  role_name?: string
  role_key?: string
  status?: number
}

export interface RoleItem {
  id: number
  role_name: string
  role_key: string
  role_sort: number
  data_scope: number
  status: number
  created_time: string
  remark: string
}

export interface RoleCreateParams {
  role_name: string
  role_key: string
  role_sort?: number
  data_scope?: number
  status?: number
  remark?: string
  menu_ids?: number[]
}

export interface DataScopeParams {
  role_id: number
  data_scope: number
  dept_ids: number[]
}

export interface OptionItem {
  id: number
  label: string
}

// ─── Interface ───────────────────────────────────────────────────────

export interface IRoleApi {
  getList(params: RoleQueryParams): Promise<PaginatedResponse<RoleItem>>
  getById(id: number): Promise<RoleItem>
  create(params: RoleCreateParams): Promise<void>
  update(params: RoleCreateParams & { id: number }): Promise<void>
  remove(id: number): Promise<void>
  updateDataScope(params: DataScopeParams): Promise<void>
  getOptions(): Promise<OptionItem[]>
  assignMenus(id: number, menu_ids: number[]): Promise<void>
}

// ─── Real (HTTP) ─────────────────────────────────────────────────────

class RealRoleApi implements IRoleApi {
  async getList(params: RoleQueryParams): Promise<PaginatedResponse<RoleItem>> {
    return request<PaginatedResponse<RoleItem>>({
      url: '/api/manager/role/list',
      method: 'GET',
      params,
    })
  }

  async getById(id: number): Promise<RoleItem> {
    return request<RoleItem>({
      url: `/api/manager/role/${id}`,
      method: 'GET',
    })
  }

  async create(params: RoleCreateParams): Promise<void> {
    await request<void>({
      url: '/api/manager/role/create',
      method: 'POST',
      data: params,
    })
  }

  async update(params: RoleCreateParams & { id: number }): Promise<void> {
    await request<void>({
      url: '/api/manager/role/update',
      method: 'POST',
      data: params,
    })
  }

  async remove(id: number): Promise<void> {
    await request<void>({
      url: `/api/manager/role/delete/${id}`,
      method: 'POST',
    })
  }

  async updateDataScope(params: DataScopeParams): Promise<void> {
    await request<void>({
      url: '/api/manager/role/data-scope',
      method: 'POST',
      data: params,
    })
  }

  async getOptions(): Promise<OptionItem[]> {
    return request<OptionItem[]>({
      url: '/api/manager/role/options',
      method: 'GET',
    })
  }

  async assignMenus(id: number, menu_ids: number[]): Promise<void> {
    await request<void>({
      url: `/api/manager/role/${id}/menus`,
      method: 'POST',
      data: { menu_ids },
    })
  }
}

// ─── Mock ────────────────────────────────────────────────────────────

class MockRoleApi implements IRoleApi {
  async getList(params: RoleQueryParams): Promise<PaginatedResponse<RoleItem>> {
    let filtered = [...mockRoleList]

    if (params.role_name) {
      filtered = filtered.filter((r) => r.role_name.includes(params.role_name!))
    }
    if (params.role_key) {
      filtered = filtered.filter((r) => r.role_key.includes(params.role_key!))
    }
    if (params.status !== undefined) {
      filtered = filtered.filter((r) => r.status === params.status)
    }

    const start = (params.page_index - 1) * params.page_size
    const end = start + params.page_size
    const list = filtered.slice(start, end)

    return { list, total: filtered.length }
  }

  async getById(id: number): Promise<RoleItem> {
    const role = mockRoleList.find((r) => r.id === id)
    if (!role) throw new Error(`Role not found: ${id}`)
    return role
  }

  async create(_params: RoleCreateParams): Promise<void> {
    // no-op in mock
  }

  async update(_params: RoleCreateParams & { id: number }): Promise<void> {
    // no-op in mock
  }

  async remove(_id: number): Promise<void> {
    // no-op in mock
  }

  async updateDataScope(_params: DataScopeParams): Promise<void> {
    // no-op in mock
  }

  async getOptions(): Promise<OptionItem[]> {
    return mockRoleOptions
  }

  async assignMenus(_id: number, _menu_ids: number[]): Promise<void> {
    // no-op in mock
  }
}

// ─── Factory ─────────────────────────────────────────────────────────

export function createRoleApi(): IRoleApi {
  return MOCK_ENABLED ? new MockRoleApi() : new RealRoleApi()
}

// ─── Module instance ─────────────────────────────────────────────────

export const roleApi = createRoleApi()
