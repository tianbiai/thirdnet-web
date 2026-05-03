/**
 * Dept API module — Strategy Factory Pattern
 *
 * Enum → Types → IDeptApi → RealDeptApi → MockDeptApi → createDeptApi → export
 */
import { request } from '@/api/request'
import { MOCK_ENABLED } from '@/config'
import { mockDeptList } from '@/mock/data/manager/dept'

// ─── Enum ────────────────────────────────────────────────────────────

/** Dept-specific operation codes */
export enum DeptResultEnum {
  Created = 0,
  Updated = 0,
  Deleted = 0,
}

// ─── Types ───────────────────────────────────────────────────────────

export interface DeptItem {
  id: number
  parent_id: number
  dept_name: string
  order_num: number
  leader: string
  phone: string
  email: string
  status: number
  created_time: string
  remark: string
  children?: DeptItem[]
}

export interface DeptCreateParams {
  parent_id: number
  dept_name: string
  order_num?: number
  leader?: string
  phone?: string
  email?: string
  status?: number
  remark?: string
}

// ─── Interface ───────────────────────────────────────────────────────

export interface IDeptApi {
  getList(): Promise<DeptItem[]>
  getById(id: number): Promise<DeptItem>
  create(params: DeptCreateParams): Promise<void>
  update(params: DeptCreateParams & { id: number }): Promise<void>
  remove(id: number): Promise<void>
  getTree(params?: { exclude_id?: number }): Promise<DeptItem[]>
}

// ─── Real (HTTP) ─────────────────────────────────────────────────────

class RealDeptApi implements IDeptApi {
  async getList(): Promise<DeptItem[]> {
    return request<DeptItem[]>({
      url: '/api/manager/dept/list',
      method: 'GET',
    })
  }

  async getById(id: number): Promise<DeptItem> {
    return request<DeptItem>({
      url: `/api/manager/dept/${id}`,
      method: 'GET',
    })
  }

  async create(params: DeptCreateParams): Promise<void> {
    await request<void>({
      url: '/api/manager/dept/create',
      method: 'POST',
      data: params,
    })
  }

  async update(params: DeptCreateParams & { id: number }): Promise<void> {
    await request<void>({
      url: '/api/manager/dept/update',
      method: 'POST',
      data: params,
    })
  }

  async remove(id: number): Promise<void> {
    await request<void>({
      url: `/api/manager/dept/delete/${id}`,
      method: 'POST',
    })
  }

  async getTree(params?: { exclude_id?: number }): Promise<DeptItem[]> {
    return request<DeptItem[]>({
      url: '/api/manager/dept/tree',
      method: 'GET',
      params,
    })
  }
}

// ─── Mock ────────────────────────────────────────────────────────────

class MockDeptApi implements IDeptApi {
  async getList(): Promise<DeptItem[]> {
    return mockDeptList
  }

  async getById(id: number): Promise<DeptItem> {
    const found = this._findDept(mockDeptList, id)
    if (!found) throw new Error(`Dept not found: ${id}`)
    return found
  }

  async create(_params: DeptCreateParams): Promise<void> {
    // no-op in mock
  }

  async update(_params: DeptCreateParams & { id: number }): Promise<void> {
    // no-op in mock
  }

  async remove(_id: number): Promise<void> {
    // no-op in mock
  }

  async getTree(_params?: { exclude_id?: number }): Promise<DeptItem[]> {
    return mockDeptList
  }

  /** Recursively search dept tree */
  private _findDept(items: DeptItem[], id: number): DeptItem | undefined {
    for (const item of items) {
      if (item.id === id) return item
      if (item.children) {
        const found = this._findDept(item.children, id)
        if (found) return found
      }
    }
    return undefined
  }
}

// ─── Factory ─────────────────────────────────────────────────────────

export function createDeptApi(): IDeptApi {
  return MOCK_ENABLED ? new MockDeptApi() : new RealDeptApi()
}

// ─── Module instance ─────────────────────────────────────────────────

export const deptApi = createDeptApi()
