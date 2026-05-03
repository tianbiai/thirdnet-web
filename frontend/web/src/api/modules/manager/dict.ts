/**
 * Dict API module — Strategy Factory Pattern
 *
 * Enum → Types → IDictApi → RealDictApi → MockDictApi → createDictApi → export
 */
import { request } from '@/api/request'
import type { PaginationParams, PaginatedResponse } from '@/api/types/common'
import { MOCK_ENABLED } from '@/config'
import { mockDictTypeList, mockDictDataList } from '@/mock/data/manager/dict'

// ─── Enum ────────────────────────────────────────────────────────────

/** Dict-specific operation codes */
export enum DictResultEnum {
  Created = 0,
  Updated = 0,
  Deleted = 0,
}

// ─── Types ───────────────────────────────────────────────────────────

export interface DictTypeQueryParams extends PaginationParams {
  dict_name?: string
  dict_type?: string
  status?: number
}

export interface DictTypeItem {
  id: number
  dict_name: string
  dict_type: string
  status: number
  created_time: string
  remark: string
}

export interface DictTypeCreateParams {
  dict_name: string
  dict_type: string
  status?: number
  remark?: string
}

export interface DictDataQueryParams extends PaginationParams {
  dict_type: string
  dict_label?: string
  status?: number
}

export interface DictDataItem {
  id: number
  dict_type: string
  dict_label: string
  dict_value: string
  dict_sort: number
  css_class: string
  status: number
  created_time: string
  remark: string
}

export interface DictDataCreateParams {
  dict_type: string
  dict_label: string
  dict_value: string
  dict_sort?: number
  css_class?: string
  status?: number
  remark?: string
}

// ─── Interface ───────────────────────────────────────────────────────

export interface IDictApi {
  // ── Dict Type ──
  getTypeList(params: DictTypeQueryParams): Promise<PaginatedResponse<DictTypeItem>>
  getTypeById(id: number): Promise<DictTypeItem>
  createType(params: DictTypeCreateParams): Promise<void>
  updateType(params: DictTypeCreateParams & { id: number }): Promise<void>
  removeType(id: number): Promise<void>

  // ── Dict Data ──
  getDataList(params: DictDataQueryParams): Promise<PaginatedResponse<DictDataItem>>
  getDataById(id: number): Promise<DictDataItem>
  createData(params: DictDataCreateParams): Promise<void>
  updateData(params: DictDataCreateParams & { id: number }): Promise<void>
  removeData(id: number): Promise<void>
  getDataByType(dict_type: string): Promise<DictDataItem[]>
}

// ─── Real (HTTP) ─────────────────────────────────────────────────────

class RealDictApi implements IDictApi {
  // ── Dict Type ──

  async getTypeList(params: DictTypeQueryParams): Promise<PaginatedResponse<DictTypeItem>> {
    return request<PaginatedResponse<DictTypeItem>>({
      url: '/api/manager/dict-type/list',
      method: 'GET',
      params,
    })
  }

  async getTypeById(id: number): Promise<DictTypeItem> {
    return request<DictTypeItem>({
      url: `/api/manager/dict-type/${id}`,
      method: 'GET',
    })
  }

  async createType(params: DictTypeCreateParams): Promise<void> {
    await request<void>({
      url: '/api/manager/dict-type/create',
      method: 'POST',
      data: params,
    })
  }

  async updateType(params: DictTypeCreateParams & { id: number }): Promise<void> {
    await request<void>({
      url: '/api/manager/dict-type/update',
      method: 'POST',
      data: params,
    })
  }

  async removeType(id: number): Promise<void> {
    await request<void>({
      url: `/api/manager/dict-type/delete/${id}`,
      method: 'POST',
    })
  }

  // ── Dict Data ──

  async getDataList(params: DictDataQueryParams): Promise<PaginatedResponse<DictDataItem>> {
    return request<PaginatedResponse<DictDataItem>>({
      url: '/api/manager/dict-data/list',
      method: 'GET',
      params,
    })
  }

  async getDataById(id: number): Promise<DictDataItem> {
    return request<DictDataItem>({
      url: `/api/manager/dict-data/${id}`,
      method: 'GET',
    })
  }

  async createData(params: DictDataCreateParams): Promise<void> {
    await request<void>({
      url: '/api/manager/dict-data/create',
      method: 'POST',
      data: params,
    })
  }

  async updateData(params: DictDataCreateParams & { id: number }): Promise<void> {
    await request<void>({
      url: '/api/manager/dict-data/update',
      method: 'POST',
      data: params,
    })
  }

  async removeData(id: number): Promise<void> {
    await request<void>({
      url: `/api/manager/dict-data/delete/${id}`,
      method: 'POST',
    })
  }

  async getDataByType(dict_type: string): Promise<DictDataItem[]> {
    return request<DictDataItem[]>({
      url: `/api/manager/dict-data/type/${dict_type}`,
      method: 'GET',
    })
  }
}

// ─── Mock ────────────────────────────────────────────────────────────

class MockDictApi implements IDictApi {
  // ── Dict Type ──

  async getTypeList(params: DictTypeQueryParams): Promise<PaginatedResponse<DictTypeItem>> {
    let filtered = [...mockDictTypeList]

    if (params.dict_name) {
      filtered = filtered.filter((d) => d.dict_name.includes(params.dict_name!))
    }
    if (params.dict_type) {
      filtered = filtered.filter((d) => d.dict_type.includes(params.dict_type!))
    }
    if (params.status !== undefined) {
      filtered = filtered.filter((d) => d.status === params.status)
    }

    const start = (params.page_index - 1) * params.page_size
    const end = start + params.page_size
    const list = filtered.slice(start, end)

    return { list, total: filtered.length }
  }

  async getTypeById(id: number): Promise<DictTypeItem> {
    const item = mockDictTypeList.find((d) => d.id === id)
    if (!item) throw new Error(`DictType not found: ${id}`)
    return item
  }

  async createType(_params: DictTypeCreateParams): Promise<void> {
    // no-op in mock
  }

  async updateType(_params: DictTypeCreateParams & { id: number }): Promise<void> {
    // no-op in mock
  }

  async removeType(_id: number): Promise<void> {
    // no-op in mock
  }

  // ── Dict Data ──

  async getDataList(params: DictDataQueryParams): Promise<PaginatedResponse<DictDataItem>> {
    let filtered = mockDictDataList.filter((d) => d.dict_type === params.dict_type)

    if (params.dict_label) {
      filtered = filtered.filter((d) => d.dict_label.includes(params.dict_label!))
    }
    if (params.status !== undefined) {
      filtered = filtered.filter((d) => d.status === params.status)
    }

    const page_index = params.page_index ?? 1
    const page_size = params.page_size ?? 10
    const start = (page_index - 1) * page_size
    const end = start + page_size
    const list = filtered.slice(start, end)

    return { list, total: filtered.length }
  }

  async getDataById(id: number): Promise<DictDataItem> {
    const item = mockDictDataList.find((d) => d.id === id)
    if (!item) throw new Error(`DictData not found: ${id}`)
    return item
  }

  async createData(_params: DictDataCreateParams): Promise<void> {
    // no-op in mock
  }

  async updateData(_params: DictDataCreateParams & { id: number }): Promise<void> {
    // no-op in mock
  }

  async removeData(_id: number): Promise<void> {
    // no-op in mock
  }

  async getDataByType(dict_type: string): Promise<DictDataItem[]> {
    return mockDictDataList.filter((d) => d.dict_type === dict_type)
  }
}

// ─── Factory ─────────────────────────────────────────────────────────

export function createDictApi(): IDictApi {
  return MOCK_ENABLED ? new MockDictApi() : new RealDictApi()
}

// ─── Module instance ─────────────────────────────────────────────────

export const dictApi = createDictApi()
