<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { operLogApi, type OperLogItem } from '@/api/modules/manager/oper-log'
import { BusinessTypeEnum } from '@/api/types/enums'
import { usePagination } from '@/composables/usePagination'
import { useDict } from '@/composables/useDict'
import HelpBubble from '@/components/HelpBubble.vue'

const { pagination, pageQuery, handleCurrentChange, handleSizeChange, setTotal } = usePagination()
const { data: operTypeOptions } = useDict('sys_oper_type')

const loading = ref(false)
const tableData = ref<OperLogItem[]>([])
const queryParams = ref<{ title: string; business_type: number | undefined; user_name: string; status: number | undefined }>({
  title: '', business_type: undefined, user_name: '', status: undefined,
})

const detailVisible = ref(false)
const detailData = ref<OperLogItem | null>(null)

async function loadTable() {
  loading.value = true
  try {
    const res = await operLogApi.getList({ ...pageQuery.value, ...queryParams.value })
    tableData.value = res.list
    setTotal(res.total)
  } finally {
    loading.value = false
  }
}

function handleQuery() {
  pagination.page_index = 1
  loadTable()
}

function resetQuery() {
  queryParams.value = { title: '', business_type: undefined, user_name: '', status: undefined }
  handleQuery()
}

function handleDetail(row: OperLogItem) {
  detailData.value = row
  detailVisible.value = true
}

async function handleBatchDelete() {
  await ElMessageBox.confirm('确认清空所有操作日志？', '提示', { type: 'warning' })
  await operLogApi.clean()
  ElMessage.success('清空成功')
  loadTable()
}

function formatBusinessType(type: number) {
  return operTypeOptions.value.find((d) => d.dict_value === String(type))?.dict_label || String(type)
}

function formatStatus(status: number) {
  return status === 0 ? '成功' : '失败'
}

onMounted(() => loadTable())
</script>

<template>
  <div class="page-container">
    <div class="page-header">
      <h2 class="page-title">操作日志</h2>
      <HelpBubble content="操作日志页面，记录系统所有操作的审计日志，支持查询和清空。" />
    </div>

    <div class="search-bar">
      <el-form :inline="true" :model="queryParams">
        <el-form-item label="操作模块">
          <el-input v-model="queryParams.title" placeholder="请输入" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="操作类型">
          <el-select v-model="queryParams.business_type" placeholder="请选择" clearable>
            <el-option v-for="d in operTypeOptions" :key="d.dict_value" :label="d.dict_label" :value="Number(d.dict_value)" />
          </el-select>
        </el-form-item>
        <el-form-item label="操作人">
          <el-input v-model="queryParams.user_name" placeholder="请输入" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="queryParams.status" placeholder="请选择" clearable>
            <el-option label="成功" :value="0" />
            <el-option label="失败" :value="1" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleQuery">搜索</el-button>
          <el-button @click="resetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="toolbar">
      <el-button type="danger" @click="handleBatchDelete">清空</el-button>
    </div>

    <el-table v-loading="loading" :data="tableData" border stripe>
      <el-table-column prop="id" label="ID" width="80" />
      <el-table-column prop="title" label="操作模块" width="140" />
      <el-table-column label="操作类型" width="100">
        <template #default="{ row }">{{ formatBusinessType(row.business_type) }}</template>
      </el-table-column>
      <el-table-column prop="request_method" label="请求方式" width="90" />
      <el-table-column prop="user_name" label="操作人" width="100" />
      <el-table-column prop="oper_ip" label="操作IP" width="130" />
      <el-table-column label="状态" width="80">
        <template #default="{ row }">
          <el-tag :type="row.status === 0 ? 'success' : 'danger'" size="small">{{ formatStatus(row.status) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="oper_time" label="操作时间" width="170" />
      <el-table-column prop="cost_time" label="耗时(ms)" width="90" />
      <el-table-column label="操作" width="80" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" size="small" @click="handleDetail(row)">详情</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination v-model:current-page="pagination.page_index" v-model:page-size="pagination.page_size" :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next" @current-change="handleCurrentChange" @size-change="handleSizeChange" />
    </div>

    <el-dialog v-model="detailVisible" title="操作日志详情" width="700px" destroy-on-close>
      <el-descriptions v-if="detailData" :column="2" border>
        <el-descriptions-item label="操作模块">{{ detailData.title }}</el-descriptions-item>
        <el-descriptions-item label="操作类型">{{ formatBusinessType(detailData.business_type) }}</el-descriptions-item>
        <el-descriptions-item label="请求方式">{{ detailData.request_method }}</el-descriptions-item>
        <el-descriptions-item label="操作人">{{ detailData.user_name }}</el-descriptions-item>
        <el-descriptions-item label="操作IP">{{ detailData.oper_ip }}</el-descriptions-item>
        <el-descriptions-item label="耗时">{{ detailData.cost_time }}ms</el-descriptions-item>
        <el-descriptions-item label="请求URL" :span="2">{{ detailData.request_url }}</el-descriptions-item>
        <el-descriptions-item label="请求方法" :span="2">{{ detailData.method }}</el-descriptions-item>
        <el-descriptions-item label="请求参数" :span="2">
          <pre class="json-pre">{{ detailData.request_param }}</pre>
        </el-descriptions-item>
        <el-descriptions-item label="返回结果" :span="2">
          <pre class="json-pre">{{ detailData.response_result }}</pre>
        </el-descriptions-item>
        <el-descriptions-item v-if="detailData.error_msg" label="错误信息" :span="2">
          <span class="error-msg">{{ detailData.error_msg }}</span>
        </el-descriptions-item>
      </el-descriptions>
    </el-dialog>
  </div>
</template>

<style scoped>
.page-container { background: #fff; border-radius: 8px; padding: 16px; }
.page-header { display: flex; align-items: center; justify-content: space-between; margin-bottom: 16px; }
.page-title { font-size: 18px; font-weight: 600; color: #1d1d1f; }
.search-bar { margin-bottom: 12px; }
.toolbar { margin-bottom: 12px; }
.pagination-bar { display: flex; justify-content: flex-end; margin-top: 12px; }
.json-pre { max-height: 200px; overflow: auto; font-size: 12px; white-space: pre-wrap; word-break: break-all; margin: 0; }
.error-msg { color: #f56c6c; font-size: 13px; }
</style>
