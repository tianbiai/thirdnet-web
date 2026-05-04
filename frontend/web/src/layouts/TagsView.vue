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
  background: rgba(255, 255, 255, 0.65);
  backdrop-filter: blur(10px);
  -webkit-backdrop-filter: blur(10px);
  border-bottom: 1px solid var(--color-border);
}
.tags-view-inner {
  display: flex;
  align-items: center;
  height: 34px;
  padding: 0 var(--space-md);
  gap: 6px;
}
.tag-item {
  display: flex;
  align-items: center;
  gap: 4px;
  height: 26px;
  padding: 0 12px;
  font-size: 12px;
  color: rgba(0, 0, 0, 0.6);
  background: rgba(0, 0, 0, 0.06);
  border-radius: var(--radius-sm);
  cursor: pointer;
  white-space: nowrap;
  transition: all 0.2s ease;
}
.tag-item:hover {
  color: var(--color-primary);
}
.tag-item.active {
  color: #ffffff;
  background: var(--color-primary);
  font-weight: 500;
}
.tag-close {
  font-size: 12px;
  border-radius: 50%;
  opacity: 0.4;
  transition: opacity 0.2s, background 0.2s;
}
.tag-item:hover .tag-close {
  opacity: 1;
}
.tag-close:hover {
  background: rgba(0, 0, 0, 0.12);
}
.tag-item.active .tag-close {
  opacity: 0.7;
}
.tag-item.active .tag-close:hover {
  opacity: 1;
  background: rgba(255, 255, 255, 0.3);
}
</style>
