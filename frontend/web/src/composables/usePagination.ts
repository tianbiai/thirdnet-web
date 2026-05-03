import { reactive, computed } from 'vue'
import type { PaginationParams } from '@/api/types/common'

export function usePagination(defaultPageSize = 20) {
  const pagination = reactive({ page_index: 1, page_size: defaultPageSize, total: 0 })
  const pageQuery = computed<PaginationParams>(() => ({ page_index: pagination.page_index, page_size: pagination.page_size }))
  function handleCurrentChange(page: number) { pagination.page_index = page }
  function handleSizeChange(size: number) { pagination.page_size = size; pagination.page_index = 1 }
  function setTotal(total: number) { pagination.total = total }
  return { pagination, pageQuery, handleCurrentChange, handleSizeChange, setTotal }
}
