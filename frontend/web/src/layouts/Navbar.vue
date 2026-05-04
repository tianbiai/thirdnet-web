<script setup lang="ts">
import { computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useAppStore } from '@/stores/app'

const emit = defineEmits<{ 'toggle-sidebar': [] }>()

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()
const appStore = useAppStore()

const currentTitle = computed(() => (route.meta?.title as string) || '')
</script>

<template>
  <div class="navbar">
    <div class="navbar-left">
      <div class="navbar-logo" @click="router.push('/')">
        <div class="navbar-logo-icon">T</div>
        <span class="navbar-logo-text">ThirdNet</span>
      </div>
      <span class="navbar-separator" />
      <el-icon class="hamburger" @click="emit('toggle-sidebar')">
        <Fold v-if="!appStore.sidebarCollapsed" />
        <Expand v-else />
      </el-icon>
      <span class="navbar-separator" />
      <span v-if="currentTitle" class="navbar-breadcrumb">{{ currentTitle }}</span>
    </div>
    <div class="navbar-right" />
  </div>
</template>

<style scoped>
.navbar {
  height: 48px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 20px;
  background: rgba(255, 255, 255, 0.72);
  backdrop-filter: blur(20px);
  -webkit-backdrop-filter: blur(20px);
  border-bottom: 1px solid var(--color-border);
}
.navbar-left {
  display: flex;
  align-items: center;
  gap: 10px;
}
.navbar-logo {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
  transition: opacity 0.2s;
}
.navbar-logo:hover {
  opacity: 0.75;
}
.navbar-logo-icon {
  width: 24px;
  height: 24px;
  background: var(--color-primary-gradient);
  border-radius: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 11px;
  font-weight: 700;
  flex-shrink: 0;
}
.navbar-logo-text {
  font-size: 13px;
  font-weight: 600;
  color: var(--color-text-primary);
  letter-spacing: -0.01em;
  white-space: nowrap;
}
.hamburger {
  font-size: 20px;
  cursor: pointer;
  color: var(--color-text-primary);
  transition: color 0.2s;
}
.hamburger:hover {
  color: var(--color-primary);
}
.navbar-separator {
  width: 1px;
  height: 14px;
  background: var(--color-divider);
}
.navbar-breadcrumb {
  font-size: 12px;
  color: var(--color-text-secondary);
}
.navbar-right {
  display: flex;
  align-items: center;
  gap: 14px;
}
.navbar-icon {
  font-size: 16px;
  color: var(--color-text-secondary);
  cursor: default;
}
</style>
