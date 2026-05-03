<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { menuApi, type MenuItem, type MenuCreateParams } from '@/api/modules/manager/menu'
import { MenuTypeEnum, StatusEnum } from '@/api/types/enums'
import { useDict } from '@/composables/useDict'
import HelpBubble from '@/components/HelpBubble.vue'

const { data: menuTypeOptions } = useDict('sys_menu_type')
const { data: statusOptions } = useDict('sys_normal_disable')

const loading = ref(false)
const tableData = ref<MenuItem[]>([])
const menuTree = ref<MenuItem[]>([])

const queryParams = ref<{ menu_name: string; status: number | undefined }>({ menu_name: '', status: undefined })

const dialogVisible = ref(false)
const dialogTitle = ref('')
const formLoading = ref(false)
const formData = ref<MenuCreateParams & { id?: number }>({
  parent_id: 0, menu_name: '', menu_type: MenuTypeEnum.Menu, path: '', component: '', permission: '', icon: '', order_num: 0, visible: 0, status: StatusEnum.Normal, remark: '',
})

async function loadTable() {
  loading.value = true
  try {
    const list = await menuApi.getList()
    tableData.value = list
  } finally {
    loading.value = false
  }
}

async function loadMenuTree() {
  menuTree.value = await menuApi.getTree()
}

function handleQuery() {
  loadTable()
}

function resetQuery() {
  queryParams.value = { menu_name: '', status: undefined }
  handleQuery()
}

function handleAdd(parentId = 0) {
  dialogTitle.value = '新增菜单'
  formData.value = { parent_id: parentId, menu_name: '', menu_type: MenuTypeEnum.Menu, path: '', component: '', permission: '', icon: '', order_num: 0, visible: 0, status: StatusEnum.Normal, remark: '' }
  dialogVisible.value = true
}

async function handleEdit(row: MenuItem) {
  dialogTitle.value = '编辑菜单'
  formData.value = { id: row.id, parent_id: row.parent_id, menu_name: row.menu_name, menu_type: row.menu_type, path: row.path, component: row.component, permission: row.permission, icon: row.icon, order_num: row.order_num, visible: row.visible, status: row.status, remark: row.remark }
  dialogVisible.value = true
}

async function handleSubmit() {
  formLoading.value = true
  try {
    if (formData.value.id) {
      await menuApi.update(formData.value as MenuCreateParams & { id: number })
    } else {
      await menuApi.create(formData.value)
    }
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadTable()
    loadMenuTree()
  } finally {
    formLoading.value = false
  }
}

async function handleDelete(row: MenuItem) {
  await ElMessageBox.confirm(`确认删除菜单「${row.menu_name}」？`, '提示', { type: 'warning' })
  await menuApi.remove(row.id)
  ElMessage.success('删除成功')
  loadTable()
  loadMenuTree()
}

function formatMenuType(type: number) {
  return menuTypeOptions.value.find((d) => d.dict_value === String.fromCharCode(type))?.dict_label || String(type)
}

function formatStatus(status: number) {
  return statusOptions.value.find((d) => d.dict_value === String(status))?.dict_label || String(status)
}

onMounted(() => {
  loadTable()
  loadMenuTree()
})
</script>

<template>
  <div class="page-container">
    <div class="page-header">
      <h2 class="page-title">菜单管理</h2>
      <HelpBubble content="菜单管理页面，支持菜单的增删改查，树形结构展示。" />
    </div>

    <div class="search-bar">
      <el-form :inline="true" :model="queryParams">
        <el-form-item label="菜单名称">
          <el-input v-model="queryParams.menu_name" placeholder="请输入" clearable @keyup.enter="handleQuery" />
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
      <el-button type="primary" @click="handleAdd(0)">新增</el-button>
    </div>

    <el-table v-loading="loading" :data="tableData" border row-key="id" :tree-props="{ children: 'children' }" default-expand-all>
      <el-table-column prop="menu_name" label="菜单名称" width="200" />
      <el-table-column label="图标" width="60" align="center">
        <template #default="{ row }">
          <el-icon v-if="row.icon"><component :is="row.icon" /></el-icon>
        </template>
      </el-table-column>
      <el-table-column label="类型" width="80" align="center">
        <template #default="{ row }">
          <el-tag v-if="row.menu_type === MenuTypeEnum.Directory" size="small">目录</el-tag>
          <el-tag v-else-if="row.menu_type === MenuTypeEnum.Menu" type="success" size="small">菜单</el-tag>
          <el-tag v-else type="info" size="small">按钮</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="order_num" label="排序" width="80" align="center" />
      <el-table-column prop="permission" label="权限标识" width="180" />
      <el-table-column prop="path" label="路由路径" width="160" />
      <el-table-column prop="component" label="组件路径" min-width="180" />
      <el-table-column label="状态" width="80" align="center">
        <template #default="{ row }">
          <el-tag :type="row.status === StatusEnum.Normal ? 'success' : 'danger'" size="small">{{ formatStatus(row.status) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="200" fixed="right">
        <template #default="{ row }">
          <el-button v-if="row.menu_type !== MenuTypeEnum.Button" link type="primary" size="small" @click="handleAdd(row.id)">新增</el-button>
          <el-button link type="primary" size="small" @click="handleEdit(row)">编辑</el-button>
          <el-button link type="danger" size="small" @click="handleDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="600px" destroy-on-close>
      <el-form :model="formData" label-width="90px">
        <el-form-item label="上级菜单">
          <el-tree-select v-model="formData.parent_id" :data="menuTree" :props="{ label: 'menu_name', value: 'id', children: 'children' }" check-strictly clearable placeholder="顶级菜单" style="width: 100%" />
        </el-form-item>
        <el-form-item label="菜单类型" required>
          <el-radio-group v-model="formData.menu_type">
            <el-radio :value="MenuTypeEnum.Directory">目录</el-radio>
            <el-radio :value="MenuTypeEnum.Menu">菜单</el-radio>
            <el-radio :value="MenuTypeEnum.Button">按钮</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="菜单名称" required>
          <el-input v-model="formData.menu_name" />
        </el-form-item>
        <el-form-item v-if="formData.menu_type !== MenuTypeEnum.Button" label="图标">
          <el-input v-model="formData.icon" />
        </el-form-item>
        <el-form-item v-if="formData.menu_type !== MenuTypeEnum.Button" label="路由路径">
          <el-input v-model="formData.path" />
        </el-form-item>
        <el-form-item v-if="formData.menu_type === MenuTypeEnum.Menu" label="组件路径">
          <el-input v-model="formData.component" />
        </el-form-item>
        <el-form-item label="权限标识">
          <el-input v-model="formData.permission" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="formData.order_num" :min="0" />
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
</style>
