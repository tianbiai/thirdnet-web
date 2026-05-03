<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { deptApi, type DeptItem, type DeptCreateParams } from '@/api/modules/manager/dept'
import { StatusEnum } from '@/api/types/enums'
import { useDict } from '@/composables/useDict'
import HelpBubble from '@/components/HelpBubble.vue'

const { data: statusOptions } = useDict('sys_normal_disable')

const loading = ref(false)
const tableData = ref<DeptItem[]>([])
const deptTree = ref<DeptItem[]>([])
const expandAll = ref(true)

const dialogVisible = ref(false)
const dialogTitle = ref('')
const formLoading = ref(false)
const formData = ref<DeptCreateParams & { id?: number }>({
  parent_id: 0, dept_name: '', order_num: 0, leader: '', phone: '', email: '', status: StatusEnum.Normal, remark: '',
})

async function loadTable() {
  loading.value = true
  try {
    tableData.value = await deptApi.getList()
  } finally {
    loading.value = false
  }
}

async function loadDeptTree() {
  deptTree.value = await deptApi.getTree()
}

function toggleExpand() {
  expandAll.value = !expandAll.value
  const table = document.querySelector('.el-table') as any
  if (table) {
    const rows = table.querySelectorAll('.el-table__row')
    // use store to handle expand
  }
}

function handleAdd(parentId = 0) {
  dialogTitle.value = '新增部门'
  formData.value = { parent_id: parentId, dept_name: '', order_num: 0, leader: '', phone: '', email: '', status: StatusEnum.Normal, remark: '' }
  dialogVisible.value = true
}

async function handleEdit(row: DeptItem) {
  dialogTitle.value = '编辑部门'
  const detail = await deptApi.getById(row.id)
  formData.value = { id: detail.id, parent_id: detail.parent_id, dept_name: detail.dept_name, order_num: detail.order_num, leader: detail.leader, phone: detail.phone, email: detail.email, status: detail.status, remark: detail.remark }
  dialogVisible.value = true
}

async function handleSubmit() {
  formLoading.value = true
  try {
    if (formData.value.id) {
      await deptApi.update(formData.value as DeptCreateParams & { id: number })
    } else {
      await deptApi.create(formData.value)
    }
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadTable()
    loadDeptTree()
  } finally {
    formLoading.value = false
  }
}

async function handleDelete(row: DeptItem) {
  await ElMessageBox.confirm(`确认删除部门「${row.dept_name}」？`, '提示', { type: 'warning' })
  await deptApi.remove(row.id)
  ElMessage.success('删除成功')
  loadTable()
  loadDeptTree()
}

function formatStatus(status: number) {
  return statusOptions.value.find((d) => d.dict_value === String(status))?.dict_label || String(status)
}

onMounted(() => {
  loadTable()
  loadDeptTree()
})
</script>

<template>
  <div class="page-container">
    <div class="page-header">
      <h2 class="page-title">部门管理</h2>
      <HelpBubble content="部门管理页面，支持部门的增删改查，树形结构展示。" />
    </div>

    <div class="toolbar">
      <el-button type="primary" @click="handleAdd(0)">新增</el-button>
    </div>

    <el-table v-loading="loading" :data="tableData" border row-key="id" :tree-props="{ children: 'children' }" :default-expand-all="expandAll">
      <el-table-column prop="dept_name" label="部门名称" width="200" />
      <el-table-column prop="order_num" label="排序" width="80" align="center" />
      <el-table-column prop="leader" label="负责人" width="120" />
      <el-table-column prop="phone" label="联系电话" width="130" />
      <el-table-column prop="email" label="邮箱" min-width="180" />
      <el-table-column label="状态" width="80" align="center">
        <template #default="{ row }">
          <el-tag :type="row.status === StatusEnum.Normal ? 'success' : 'danger'" size="small">{{ formatStatus(row.status) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="created_time" label="创建时间" width="170" />
      <el-table-column label="操作" width="200" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" size="small" @click="handleAdd(row.id)">新增</el-button>
          <el-button link type="primary" size="small" @click="handleEdit(row)">编辑</el-button>
          <el-button link type="danger" size="small" @click="handleDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="500px" destroy-on-close>
      <el-form :model="formData" label-width="90px">
        <el-form-item label="上级部门">
          <el-tree-select v-model="formData.parent_id" :data="deptTree" :props="{ label: 'dept_name', value: 'id', children: 'children' }" check-strictly clearable placeholder="顶级部门" style="width: 100%" />
        </el-form-item>
        <el-form-item label="部门名称" required>
          <el-input v-model="formData.dept_name" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="formData.order_num" :min="0" />
        </el-form-item>
        <el-form-item label="负责人">
          <el-input v-model="formData.leader" />
        </el-form-item>
        <el-form-item label="联系电话">
          <el-input v-model="formData.phone" />
        </el-form-item>
        <el-form-item label="邮箱">
          <el-input v-model="formData.email" />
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
.toolbar { margin-bottom: 12px; }
</style>
