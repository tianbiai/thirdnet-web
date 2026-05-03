/**
 * OperLog API module — Strategy Factory Pattern
 *
 * Enum → Types → IOperLogApi → RealOperLogApi → MockOperLogApi → createOperLogApi → export
 */
import { request } from '@/api/request'
import type { PaginatedResponse } from '@/api/types/common'
import { MOCK_ENABLED } from '@/config'
import { mockOperLogList } from '@/mock/data/manager/oper-log'

// ─── Enum ────────────────────────────────────────────────────────────

/** OperLog-specific operation codes */
export enum OperLogResultEnum {
  Deleted = 0,
  Cleaned = 0,
}

// ─── Types ───────────────────────────────────────────────────────────

export interface OperLogQueryParams {
  title?: string
  business_type?: number
  user_name?: string
  status?: number
  page_index: number
  page_size: number
}

export interface OperLogItem {
  id: number
  title: string
  business_type: number
  method: string
  request_url: string
  request_method: string
  user_name: string
  oper_ip: string
  oper_time: string
  cost_time: number
  status: number
  error_msg: string
}

// ─── Interface ───────────────────────────────────────────────────────

export interface IOperLogApi {
  getList(params: OperLogQueryParams): Promise<PaginatedResponse<OperLogItem>>
  removeByIds(ids: string): Promise<void>
  clean(): Promise<void>
}

// ─── Real (HTTP) ─────────────────────────────────────────────────────

class RealOperLogApi implements IOperLogApi {
  async getList(params: OperLogQueryParams): Promise<PaginatedResponse<OperLogItem>> {
    return request<PaginatedResponse<OperLogItem>>({
      url: '/api/manager/oper-log/list',
      method: 'GET',
      params,
    })
  }

  async removeByIds(ids: string): Promise<void> {
    await request<void>({
      url: `/api/manager/oper-log/delete/${ids}`,
      method: 'POST',
    })
  }

  async clean(): Promise<void> {
    await request<void>({
      url: '/api/manager/oper-log/clean',
      method: 'POST',
    })
  }
}

// ─── Mock ────────────────────────────────────────────────────────────

class MockOperLogApi implements IOperLogApi {
  async getList(params: OperLogQueryParams): Promise<PaginatedResponse<OperLogItem>> {
    let filtered = [...mockOperLogList]

    if (params.title) {
      filtered = filtered.filter((l) => l.title.includes(params.title!))
    }
    if (params.business_type !== undefined) {
      filtered = filtered.filter((l) => l.business_type === params.business_type)
    }
    if (params.user_name) {
      filtered = filtered.filter((l) => l.user_name.includes(params.user_name!))
    }
    if (params.status !== undefined) {
      filtered = filtered.filter((l) => l.status === params.status)
    }

    const start = (params.page_index - 1) * params.page_size
    const end = start + params.page_size
    const list = filtered.slice(start, end)

    return { list, total: filtered.length }
  }

  async removeByIds(_ids: string): Promise<void> {
    // no-op in mock
  }

  async clean(): Promise<void> {
    // no-op in mock
  }
}

// ─── Factory ─────────────────────────────────────────────────────────

export function createOperLogApi(): IOperLogApi {
  return MOCK_ENABLED ? new MockOperLogApi() : new RealOperLogApi()
}

// ─── Module instance ─────────────────────────────────────────────────

export const operLogApi = createOperLogApi()
