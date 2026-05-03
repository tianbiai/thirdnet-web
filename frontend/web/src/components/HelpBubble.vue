<script setup lang="ts">
import { MOCK_ENABLED } from '@/config'

defineProps<{
  content: string
  placement?: string
}>()
</script>

<template>
  <el-popover v-if="MOCK_ENABLED" :placement="placement || 'bottom-end'" :width="300" trigger="click">
    <template #reference>
      <el-icon class="help-bubble-icon"><QuestionFilled /></el-icon>
    </template>
    <div class="help-bubble-content">{{ content }}</div>
  </el-popover>
</template>

<style scoped>
.help-bubble-icon {
  cursor: pointer;
  font-size: 18px;
  color: #909399;
}
.help-bubble-content {
  font-size: 14px;
  line-height: 1.6;
  color: #606266;
}
</style>
