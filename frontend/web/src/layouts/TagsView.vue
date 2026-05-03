<script setup lang="ts">
import { watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useTagsViewStore } from '@/stores/tagsView'

const route = useRoute()
const router = useRouter()
const tagsViewStore = useTagsViewStore()

watch(() => route.path, () => tagsViewStore.addView(route), { immediate: true })

function handleClose(path: string) {
  const nextPath = tagsViewStore.removeView(path)
  if (nextPath) router.push(nextPath)
}

function handleClick(path: string) {
  router.push(path)
}

function handleContext(e: MouseEvent, path: string) {
  e.preventDefault()
}
</script>

<template>
  <div class="tags-view">
    <el-scrollbar>
      <div class="tags-view-inner">
        <div v-for="tag in tagsViewStore.visitedViews" :key="tag.path" class="tag-item" :class="{ active: tag.path === tagsViewStore.activePath }" @click="handleClick(tag.path)" @contextmenu="handleContext($event, tag.path)">
          <span class="tag-title">{{ tag.title }}</span>
          <el-icon v-if="!tag.affix" class="tag-close" @click.stop="handleClose(tag.path)"><Close /></el-icon>
        </div>
      </div>
    </el-scrollbar>
  </div>
</template>

<style scoped>
.tags-view {
  height: 34px;
  background: #ffffff;
  border-bottom: 1px solid #f0f0f0;
}
.tags-view-inner {
  display: flex;
  align-items: center;
  height: 34px;
  padding: 0 8px;
  gap: 4px;
}
.tag-item {
  display: flex;
  align-items: center;
  gap: 4px;
  height: 26px;
  padding: 0 8px;
  font-size: 12px;
  color: #606266;
  background: #f5f5f7;
  border-radius: 3px;
  cursor: pointer;
  white-space: nowrap;
  transition: all 0.2s;
}
.tag-item:hover {
  color: var(--el-color-primary);
}
.tag-item.active {
  color: #ffffff;
  background: var(--el-color-primary);
}
.tag-close {
  font-size: 12px;
  border-radius: 50%;
  transition: background 0.2s;
}
.tag-close:hover {
  background: rgba(0, 0, 0, 0.12);
}
.tag-item.active .tag-close:hover {
  background: rgba(255, 255, 255, 0.3);
}
</style>
