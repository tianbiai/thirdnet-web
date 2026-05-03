<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { userApi, type UserItem, type UserCreateParams, type UserUpdateParams } from '@/api/modules/manager/user'
import { roleApi, type OptionItem } from '@/api/modules/manager/role'
import { StatusEnum } from '@/api/types/enums'
import { usePagination } from '@/composables/usePagination'
import { useDict } from '@/composables/useDict'
import { usePermission } from '@/composables/usePermission'
import HelpBubble from '@/components/HelpBubble.vue'

const { hasPermi } = usePermission()
const { pagination, pageQuery, handleCurrentChange, handleSizeChange, setTotal } = usePagination()
const { data: statusOptions } = useDict('sys_user_status')

const loading = ref(false)
const tableData = ref<UserItem[]>([])
const roleOptions = ref<OptionItem[]>([])

const queryParams = ref<{ user_name: string; status: number | undefined; dept_id: number | undefined }>({
  user_name: '',
  status: undefined,
  dept_id: undefined,
})

const dialogVisible = ref(false)
const dialogTitle = ref('')
const formLoading = ref(false)
const formRef = ref()
const formData = ref<UserCreateParams & { id?: number }>({
  user_name: '', nick_name: '', password: '', email: '', phone: '', dept_id: undefined, status: StatusEnum.Normal, remark: '', role_ids: [],
})

async function loadTable() {
  loading.value = true
  try {
    const res = await userApi.getList({ ...pageQuery.value, ...queryParams.value })
    tableData.value = res.list
    setTotal(res.total)
  } finally {
    loading.value = false
  }
}

async function loadRoleOptions() {
  roleOptions.value = await roleApi.getOptions()
}

function handleQuery() {
  pagination.page_index = 1
  loadTable()
}

function resetQuery() {
  queryParams.value = { user_name: '', status: undefined, dept_id: undefined }
  handleQuery()
}

function handleAdd() {
  dialogTitle.value = '新增用户'
  formData.value = { user_name: '', nick_name: '', password: '', email: '', phone: '', dept_id: undefined, status: StatusEnum.Normal, remark: '', role_ids: [] }
  dialogVisible.value = true
}

async function handleEdit(row: UserItem) {
  dialogTitle.value = '编辑用户'
  const detail = await userApi.getById(row.id)
  formData.value = {
    id: detail.id,
    user_name: detail.user_name,
    nick_name: detail.nick_name,
    password: '',
    email: detail.email,
    phone: detail.phone,
    dept_id: detail.dept_id,
    status: detail.status,
    remark: detail.remark,
    role_ids: detail.roles?.map((r) => r.id) || [],
  }
  dialogVisible.value = true
}

async function handleSubmit() {
  formLoading.value = true
  try {
    if (formData.value.id) {
      const { id, ...params } = formData.value as UserUpdateParams & { id: number }
      await userApi.update({ id, ...params })
    } else {
      await userApi.create(formData.value)
    }
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadTable()
  } finally {
    formLoading.value = false
  }
}

async function handleDelete(row: UserItem) {
  await ElMessageBox.confirm(`确认删除用户「${row.user_name}」？`, '提示', { type: 'warning' })
  await userApi.remove(row.id)
  ElMessage.success('删除成功')
  loadTable()
}

async function handleResetPwd(row: UserItem) {
  await ElMessageBox.confirm(`确认重置用户「${row.user_name}」的密码？`, '提示', { type: 'warning' })
  await userApi.resetPassword(row.id, '123456')
  ElMessage.success('密码已重置为 123456')
}

function formatStatus(status: number) {
  const opt = statusOptions.value.find((d) => d.dict_value === String(status))
  return opt?.dict_label || String(status)
}

onMounted(() => {
  loadTable()
  loadRoleOptions()
})
</script>

<template>
  <div class="page-container">
    <div class="page-header">
      <h2 class="page-title">用户管理</h2>
      <HelpBubble content="用户管理页面，支持用户的增删改查、密码重置、角色分配。" />
    </div>

    <div class="search-bar">
      <el-form :inline="true" :model="queryParams">
        <el-form-item label="用户名">
          <el-input v-model="queryParams.user_name" placeholder="请输入" clearable @keyup.enter="handleQuery" />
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
      <el-button v-permission="['sys:user:add']" type="primary" @click="handleAdd">新增</el-button>
    </div>

    <el-table v-loading="loading" :data="tableData" border stripe>
      <el-table-column prop="id" label="ID" width="80" />
      <el-table-column prop="user_name" label="用户名" width="120" />
      <el-table-column prop="nick_name" label="昵称" width="120" />
      <el-table-column prop="dept_id" label="部门ID" width="80" />
      <el-table-column prop="email" label="邮箱" min-width="160" />
      <el-table-column prop="phone" label="手机号" width="130" />
      <el-table-column label="状态" width="80">
        <template #default="{ row }">
          <el-tag :type="row.status === StatusEnum.Normal ? 'success' : 'danger'" size="small">{{ formatStatus(row.status) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="created_time" label="创建时间" width="170" />
      <el-table-column label="操作" width="240" fixed="right">
        <template #default="{ row }">
          <el-button v-permission="['sys:user:edit']" link type="primary" size="small" @click="handleEdit(row)">编辑</el-button>
          <el-button v-permission="['sys:user:remove']" link type="danger" size="small" @click="handleDelete(row)">删除</el-button>
          <el-button v-permission="['sys:user:resetPwd']" link type="warning" size="small" @click="handleResetPwd(row)">重置密码</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination v-model:current-page="pagination.page_index" v-model:page-size="pagination.page_size" :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next" @current-change="handleCurrentChange" @size-change="handleSizeChange" />
    </div>

    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="500px" destroy-on-close>
      <el-form ref="formRef" :model="formData" label-width="80px">
        <el-form-item label="用户名" required>
          <el-input v-model="formData.user_name" :disabled="!!formData.id" />
        </el-form-item>
        <el-form-item label="昵称" required>
          <el-input v-model="formData.nick_name" />
        </el-form-item>
        <el-form-item v-if="!formData.id" label="密码" required>
          <el-input v-model="formData.password" type="password" show-password />
        </el-form-item>
        <el-form-item label="邮箱">
          <el-input v-model="formData.email" />
        </el-form-item>
        <el-form-item label="手机号">
          <el-input v-model="formData.phone" />
        </el-form-item>
        <el-form-item label="角色">
          <el-select v-model="formData.role_ids" multiple placeholder="请选择角色">
            <el-option v-for="r in roleOptions" :key="r.id" :label="r.label" :value="r.id" />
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
