<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { dictApi, type DictTypeItem, type DictTypeCreateParams, type DictDataItem, type DictDataCreateParams } from '@/api/modules/manager/dict'
import { StatusEnum } from '@/api/types/enums'
import { usePagination } from '@/composables/usePagination'
import { useDict } from '@/composables/useDict'
import { useActionLoading } from '@/composables/useActionLoading'
import HelpBubble from '@/components/HelpBubble.vue'

const { pagination, pageQuery, handleCurrentChange, handleSizeChange, setTotal } = usePagination()
const { data: statusOptions, formatLabel: formatStatus } = useDict('sys_normal_disable')
const { isLoading, isAnyLoading, withLoading } = useActionLoading()

const loading = ref(false)
const tableData = ref<DictTypeItem[]>([])
const queryParams = ref<{ dict_name: string; dict_type: string; status: number | undefined }>({
  dict_name: '', dict_type: '', status: undefined,
})

const typeDialogVisible = ref(false)
const typeDialogTitle = ref('')
const typeFormLoading = ref(false)
const typeFormData = ref<DictTypeCreateParams & { id?: number }>({
  dict_name: '', dict_type: '', status: StatusEnum.Normal, remark: '',
})

const dataListVisible = ref(false)
const dataEditVisible = ref(false)
const dataDialogTitle = ref('')
const dataFormLoading = ref(false)
const dataFormData = ref<DictDataCreateParams & { id?: number }>({
  dict_type: '', dict_label: '', dict_value: '', dict_sort: 0, css_class: '', status: StatusEnum.Normal, remark: '',
})
const dataPagination = ref({ page_index: 1, page_size: 10, total: 0 })
const dataTableData = ref<DictDataItem[]>([])
const dataLoading = ref(false)
const currentDictType = ref('')

async function loadTable() {
  loading.value = true
  try {
    const res = await dictApi.getTypeList({ ...pageQuery.value, ...queryParams.value })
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
  queryParams.value = { dict_name: '', dict_type: '', status: undefined }
  handleQuery()
}

function handleAddType() {
  typeDialogTitle.value = '新增字典类型'
  typeFormData.value = { dict_name: '', dict_type: '', status: StatusEnum.Normal, remark: '' }
  typeDialogVisible.value = true
}

async function handleEditType(row: DictTypeItem) {
  await withLoading(`editType-${row.id}`, async () => {
    typeDialogTitle.value = '编辑字典类型'
    const detail = await dictApi.getTypeById(row.id)
    typeFormData.value = { id: detail.id, dict_name: detail.dict_name, dict_type: detail.dict_type, status: detail.status, remark: detail.remark }
    typeDialogVisible.value = true
  })
}

async function handleSubmitType() {
  typeFormLoading.value = true
  try {
    if (typeFormData.value.id) {
      await dictApi.updateType(typeFormData.value as DictTypeCreateParams & { id: number })
    } else {
      await dictApi.createType(typeFormData.value)
    }
    ElMessage.success('操作成功')
    typeDialogVisible.value = false
    loadTable()
  } finally {
    typeFormLoading.value = false
  }
}

async function handleDeleteType(row: DictTypeItem) {
  await ElMessageBox.confirm(`确认删除字典类型「${row.dict_name}」？`, '提示', { type: 'warning' })
  await withLoading(`deleteType-${row.id}`, async () => {
    await dictApi.removeType(row.id)
    ElMessage.success('删除成功')
    loadTable()
  })
}

async function handleViewData(row: DictTypeItem) {
  currentDictType.value = row.dict_type
  dataPagination.value.page_index = 1
  dataListVisible.value = true
  loadData()
}

async function loadData() {
  dataLoading.value = true
  try {
    const res = await dictApi.getDataList({ dict_type: currentDictType.value, page_index: dataPagination.value.page_index, page_size: dataPagination.value.page_size })
    dataTableData.value = res.list
    dataPagination.value.total = res.total
  } finally {
    dataLoading.value = false
  }
}

function handleAddData() {
  dataDialogTitle.value = '新增字典数据'
  dataFormData.value = { dict_type: currentDictType.value, dict_label: '', dict_value: '', dict_sort: 0, css_class: '', status: StatusEnum.Normal, remark: '' }
  dataEditVisible.value = true
}

function handleEditData(row: DictDataItem) {
  dataDialogTitle.value = '编辑字典数据'
  dataFormData.value = { ...row }
  dataEditVisible.value = true
}

async function handleSubmitData() {
  dataFormLoading.value = true
  try {
    if (dataFormData.value.id) {
      await dictApi.updateData(dataFormData.value as DictDataCreateParams & { id: number })
    } else {
      await dictApi.createData(dataFormData.value)
    }
    ElMessage.success('操作成功')
    dataEditVisible.value = false
    loadData()
  } finally {
    dataFormLoading.value = false
  }
}

async function handleDeleteData(row: DictDataItem) {
  await ElMessageBox.confirm(`确认删除字典数据「${row.dict_label}」？`, '提示', { type: 'warning' })
  await withLoading(`deleteData-${row.id}`, async () => {
    await dictApi.removeData(row.id)
    ElMessage.success('删除成功')
    loadData()
  })
}

onMounted(() => loadTable())
</script>

<template>
  <div class="page-container">
    <div class="page-header">
      <h2 class="page-title">字典管理</h2>
      <HelpBubble content="字典管理页面，支持字典类型和字典数据的增删改查。" />
    </div>

    <div class="search-bar">
      <el-form :inline="true" :model="queryParams">
        <el-form-item label="字典名称">
          <el-input v-model="queryParams.dict_name" placeholder="请输入" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="字典类型">
          <el-input v-model="queryParams.dict_type" placeholder="请输入" clearable @keyup.enter="handleQuery" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="queryParams.status" placeholder="请选择" clearable>
            <el-option v-for="d in statusOptions" :key="d.dict_value" :label="d.dict_label" :value="Number(d.dict_value)" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :disabled="loading" @click="handleQuery">搜索</el-button>
          <el-button :disabled="loading" @click="resetQuery">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="toolbar">
      <el-button type="primary" @click="handleAddType">新增</el-button>
    </div>

    <el-table v-loading="loading" :data="tableData" border stripe>
      <el-table-column prop="id" label="ID" width="80" />
      <el-table-column prop="dict_name" label="字典名称" min-width="180" />
      <el-table-column prop="dict_type" label="字典类型" min-width="180" />
      <el-table-column label="状态" width="80">
        <template #default="{ row }">
          <el-tag :type="row.status === StatusEnum.Normal ? 'success' : 'danger'" size="small">{{ formatStatus(row.status) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="remark" label="备注" min-width="160" />
      <el-table-column prop="created_time" label="创建时间" min-width="170" />
      <el-table-column label="操作" width="240" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" size="small" :disabled="isAnyLoading()" @click="handleViewData(row)">字典数据</el-button>
          <el-button link type="primary" size="small" :loading="isLoading(`editType-${row.id}`)" :disabled="isAnyLoading()" @click="handleEditType(row)">编辑</el-button>
          <el-button link type="danger" size="small" :loading="isLoading(`deleteType-${row.id}`)" :disabled="isAnyLoading()" @click="handleDeleteType(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination v-model:current-page="pagination.page_index" v-model:page-size="pagination.page_size" :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next" @current-change="handleCurrentChange" @size-change="handleSizeChange" />
    </div>

    <!-- 字典类型弹窗 -->
    <el-dialog v-model="typeDialogVisible" :title="typeDialogTitle" width="500px" destroy-on-close>
      <el-form :model="typeFormData" label-width="90px">
        <el-form-item label="字典名称" required>
          <el-input v-model="typeFormData.dict_name" />
        </el-form-item>
        <el-form-item label="字典类型" required>
          <el-input v-model="typeFormData.dict_type" />
        </el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="typeFormData.status">
            <el-radio v-for="d in statusOptions" :key="d.dict_value" :value="Number(d.dict_value)">{{ d.dict_label }}</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="typeFormData.remark" type="textarea" :rows="3" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="typeDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="typeFormLoading" @click="handleSubmitType">确定</el-button>
      </template>
    </el-dialog>

    <!-- 字典数据列表弹窗 -->
    <el-dialog v-model="dataListVisible" :title="`字典数据 - ${currentDictType}`" width="800px" destroy-on-close>
      <div class="toolbar">
        <el-button type="primary" @click="handleAddData">新增</el-button>
      </div>
      <el-table v-loading="dataLoading" :data="dataTableData" border stripe>
        <el-table-column prop="id" label="ID" width="80" />
        <el-table-column prop="dict_label" label="字典标签" min-width="140" />
        <el-table-column prop="dict_value" label="字典值" min-width="140" />
        <el-table-column prop="dict_sort" label="排序" width="80" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === StatusEnum.Normal ? 'success' : 'danger'" size="small">{{ formatStatus(row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="140">
          <template #default="{ row }">
            <el-button link type="primary" size="small" :disabled="isAnyLoading()" @click="handleEditData(row)">编辑</el-button>
            <el-button link type="danger" size="small" :loading="isLoading(`deleteData-${row.id}`)" :disabled="isAnyLoading()" @click="handleDeleteData(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>

    <!-- 字典数据编辑弹窗 -->
    <el-dialog v-model="dataEditVisible" :title="dataDialogTitle" width="500px" destroy-on-close append-to-body>
      <el-form :model="dataFormData" label-width="90px">
        <el-form-item label="字典标签" required>
          <el-input v-model="dataFormData.dict_label" />
        </el-form-item>
        <el-form-item label="字典值" required>
          <el-input v-model="dataFormData.dict_value" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="dataFormData.dict_sort" :min="0" />
        </el-form-item>
        <el-form-item label="样式属性">
          <el-input v-model="dataFormData.css_class" />
        </el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="dataFormData.status">
            <el-radio v-for="d in statusOptions" :key="d.dict_value" :value="Number(d.dict_value)">{{ d.dict_label }}</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="dataFormData.remark" type="textarea" :rows="3" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dataEditVisible = false">取消</el-button>
        <el-button type="primary" :loading="dataFormLoading" @click="handleSubmitData">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

