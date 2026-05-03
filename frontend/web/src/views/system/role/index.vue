<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { roleApi, type RoleItem, type RoleCreateParams } from '@/api/modules/manager/role'
import { StatusEnum } from '@/api/types/enums'
import { usePagination } from '@/composables/usePagination'
import { useDict } from '@/composables/useDict'
import { usePermission } from '@/composables/usePermission'
import HelpBubble from '@/components/HelpBubble.vue'

const { hasPermi } = usePermission()
const { pagination, pageQuery, handleCurrentChange, handleSizeChange, setTotal } = usePagination()
const { data: statusOptions } = useDict('sys_normal_disable')
const { data: dataScopeOptions } = useDict('sys_data_scope')

const loading = ref(false)
const tableData = ref<RoleItem[]>([])
const queryParams = ref<{ role_name: string; role_key: string; status: number | undefined }>({
  role_name: '', role_key: '', status: undefined,
})

const dialogVisible = ref(false)
const dialogTitle = ref('')
const formLoading = ref(false)
const formData = ref<RoleCreateParams & { id?: number }>({
  role_name: '', role_key: '', role_sort: 0, data_scope: 1, status: StatusEnum.Normal, remark: '', menu_ids: [],
})

async function loadTable() {
  loading.value = true
  try {
    const res = await roleApi.getList({ ...pageQuery.value, ...queryParams.value })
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
  queryParams.value = { role_name: '', role_key: '', status: undefined }
  handleQuery()
}

function handleAdd() {
  dialogTitle.value = '新增角色'
  formData.value = { role_name: '', role_key: '', role_sort: 0, data_scope: 1, status: StatusEnum.Normal, remark: '', menu_ids: [] }
  dialogVisible.value = true
}

async function handleEdit(row: RoleItem) {
  dialogTitle.value = '编辑角色'
  const detail = await roleApi.getById(row.id)
  formData.value = { id: detail.id, role_name: detail.role_name, role_key: detail.role_key, role_sort: detail.role_sort, data_scope: detail.data_scope, status: detail.status, remark: detail.remark, menu_ids: [] }
  dialogVisible.value = true
}

async function handleSubmit() {
  formLoading.value = true
  try {
    if (formData.value.id) {
      await roleApi.update(formData.value as RoleCreateParams & { id: number })
    } else {
      await roleApi.create(formData.value)
    }
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadTable()
  } finally {
    formLoading.value = false
  }
}

async function handleDelete(row: RoleItem) {
  await ElMessageBox.confirm(`确认删除角色「${row.role_name}」？`, '提示', { type: 'warning' })
  await roleApi.remove(row.id)
  ElMessage.success('删除成功')
  loadTable()
}

function formatStatus(status: number) {
  return statusOptions.value.find((d) => d.dict_value === String(status))?.dict_label || String(status)
}

function formatDataScope(scope: number) {
  return dataScopeOptions.value.find((d) => d.dict_value === String(scope))?.dict_label || String(scope)
}

onMounted(() => loadTable())
</script>

<template>
  <div class="page-container">
    <div class="page-header">
      <h2 class="page-title">角色管理</h2>
      <HelpBubble content="角色管理页面，支持角色的增删改查、数据权限设置。" />
    </div>

    <div class="search-bar">
      <el-form :inline="true" :model="queryParams">
        <el-form-item label="角色名称">
          <el-input v-model="queryParams.role_name" placeholder="请输入" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="权限字符">
          <el-input v-model="queryParams.role_key" placeholder="请输入" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="queryParams.status" placeholder="请选择" clearable>
            <el-option v-for="d in statusOptions" :key="d.dict_value" :label="d.dict_label" :value="Number(d.dict_value)" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleQuery">搜索</el-button>
          <el-button @click="resetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="toolbar">
      <el-button v-permission="['sys:role:add']" type="primary" @click="handleAdd">新增</el-button>
    </div>

    <el-table v-loading="loading" :data="tableData" border stripe>
      <el-table-column prop="id" label="ID" width="80" />
      <el-table-column prop="role_name" label="角色名称" width="150" />
      <el-table-column prop="role_key" label="权限字符" width="150" />
      <el-table-column prop="role_sort" label="排序" width="80" />
      <el-table-column label="数据范围" width="130">
        <template #default="{ row }">{{ formatDataScope(row.data_scope) }}</template>
      </el-table-column>
      <el-table-column label="状态" width="80">
        <template #default="{ row }">
          <el-tag :type="row.status === StatusEnum.Normal ? 'success' : 'danger'" size="small">{{ formatStatus(row.status) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="created_time" label="创建时间" width="170" />
      <el-table-column label="操作" width="180" fixed="right">
        <template #default="{ row }">
          <el-button v-permission="['sys:role:edit']" link type="primary" size="small" @click="handleEdit(row)">编辑</el-button>
          <el-button v-permission="['sys:role:remove']" link type="danger" size="small" @click="handleDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination v-model:current-page="pagination.page_index" v-model:page-size="pagination.page_size" :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next" @current-change="handleCurrentChange" @size-change="handleSizeChange" />
    </div>

    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="500px" destroy-on-close>
      <el-form :model="formData" label-width="90px">
        <el-form-item label="角色名称" required>
          <el-input v-model="formData.role_name" />
        </el-form-item>
        <el-form-item label="权限字符" required>
          <el-input v-model="formData.role_key" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="formData.role_sort" :min="0" />
        </el-form-item>
        <el-form-item label="数据范围">
          <el-select v-model="formData.data_scope">
            <el-option v-for="d in dataScopeOptions" :key="d.dict_value" :label="d.dict_label" :value="Number(d.dict_value)" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="formData.status">
            <el-radio v-for="d in statusOptions" :key="d.dict_value" :value="Number(d.dict_value)">{{ d.dict_label }}</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="formData.remark" type="textarea" :rows="3" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="formLoading" @click="handleSubmit">确定</el-button>
      </template>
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
</style>
