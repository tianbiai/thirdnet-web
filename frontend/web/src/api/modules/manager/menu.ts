/**
 * Menu API module — Strategy Factory Pattern
 *
 * Enum → Types → IMenuApi → RealMenuApi → MockMenuApi → createMenuApi → export
 */
import { request } from '@/api/request'
import { MOCK_ENABLED } from '@/config'
import { mockMenuList } from '@/mock/data/manager/menu'

// ─── Enum ────────────────────────────────────────────────────────────

/** Menu-specific operation codes */
export enum MenuResultEnum {
  Created = 0,
  Updated = 0,
  Deleted = 0,
}

// ─── Types ───────────────────────────────────────────────────────────

export interface MenuItem {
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
  created_time: string
  remark: string
  children?: MenuItem[]
}

export interface MenuCreateParams {
  parent_id: number
  menu_name: string
  menu_type: number
  path?: string
  component?: string
  permission?: string
  icon?: string
  order_num?: number
  visible?: number
  status?: number
  remark?: string
}

// ─── Interface ───────────────────────────────────────────────────────

export interface IMenuApi {
  getList(): Promise<MenuItem[]>
  getById(id: number): Promise<MenuItem>
  create(params: MenuCreateParams): Promise<void>
  update(params: MenuCreateParams & { id: number }): Promise<void>
  remove(id: number): Promise<void>
  getTree(): Promise<MenuItem[]>
}

// ─── Real (HTTP) ─────────────────────────────────────────────────────

class RealMenuApi implements IMenuApi {
  async getList(): Promise<MenuItem[]> {
    return request<MenuItem[]>({
      url: '/api/manager/menu/list',
      method: 'GET',
    })
  }

  async getById(id: number): Promise<MenuItem> {
    return request<MenuItem>({
      url: `/api/manager/menu/${id}`,
      method: 'GET',
    })
  }

  async create(params: MenuCreateParams): Promise<void> {
    await request<void>({
      url: '/api/manager/menu/create',
      method: 'POST',
      data: params,
    })
  }

  async update(params: MenuCreateParams & { id: number }): Promise<void> {
    await request<void>({
      url: '/api/manager/menu/update',
      method: 'POST',
      data: params,
    })
  }

  async remove(id: number): Promise<void> {
    await request<void>({
      url: `/api/manager/menu/delete/${id}`,
      method: 'POST',
    })
  }

  async getTree(): Promise<MenuItem[]> {
    return request<MenuItem[]>({
      url: '/api/manager/menu/tree',
      method: 'GET',
    })
  }
}

// ─── Mock ────────────────────────────────────────────────────────────

class MockMenuApi implements IMenuApi {
  async getList(): Promise<MenuItem[]> {
    return mockMenuList
  }

  async getById(id: number): Promise<MenuItem> {
    const found = this._findMenu(mockMenuList, id)
    if (!found) throw new Error(`Menu not found: ${id}`)
    return found
  }

  async create(_params: MenuCreateParams): Promise<void> {
    // no-op in mock
  }

  async update(_params: MenuCreateParams & { id: number }): Promise<void> {
    // no-op in mock
  }

  async remove(_id: number): Promise<void> {
    // no-op in mock
  }

  async getTree(): Promise<MenuItem[]> {
    return mockMenuList
  }

  /** Recursively search menu tree */
  private _findMenu(items: MenuItem[], id: number): MenuItem | undefined {
    for (const item of items) {
      if (item.id === id) return item
      if (item.children) {
        const found = this._findMenu(item.children, id)
        if (found) return found
      }
    }
    return undefined
  }
}

// ─── Factory ─────────────────────────────────────────────────────────

export function createMenuApi(): IMenuApi {
  return MOCK_ENABLED ? new MockMenuApi() : new RealMenuApi()
}

// ─── Module instance ─────────────────────────────────────────────────

export const menuApi = createMenuApi()
