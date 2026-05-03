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

function handleLogout() {
  authStore.logout()
}

function handleCommand(command: string) {
  if (command === 'logout') handleLogout()
  else if (command === 'dashboard') router.push('/dashboard')
}
</script>

<template>
  <div class="navbar">
    <div class="navbar-left">
      <el-icon class="hamburger" @click="emit('toggle-sidebar')">
        <Fold v-if="!appStore.sidebarCollapsed" />
        <Expand v-else />
      </el-icon>
      <span class="navbar-separator" />
      <span v-if="currentTitle" class="navbar-breadcrumb">{{ currentTitle }}</span>
    </div>
    <div class="navbar-right">
      <el-icon class="navbar-icon"><Bell /></el-icon>
      <el-icon class="navbar-icon"><Setting /></el-icon>
      <span class="navbar-separator" />
      <el-dropdown trigger="click" @command="handleCommand">
        <span class="user-info">
          <span class="user-avatar">
            <img v-if="authStore.currentUser?.avatar" :src="authStore.currentUser.avatar" alt="" />
            <span v-else>{{ (authStore.currentUser?.nick_name || authStore.currentUser?.user_name || 'U')[0] }}</span>
          </span>
          <span class="user-name">{{ authStore.currentUser?.nick_name || authStore.currentUser?.user_name || '' }}</span>
          <el-icon class="el-icon--right"><ArrowDown /></el-icon>
        </span>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item command="dashboard">首页</el-dropdown-item>
            <el-dropdown-item command="logout" divided>退出登录</el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
    </div>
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
  color: rgba(0, 0, 0, 0.35);
}
.navbar-right {
  display: flex;
  align-items: center;
  gap: 14px;
}
.navbar-icon {
  font-size: 16px;
  color: rgba(0, 0, 0, 0.35);
  cursor: default;
}
.user-info {
  display: flex;
  align-items: center;
  gap: 6px;
  cursor: pointer;
  font-size: 11px;
  color: var(--color-text-primary);
  font-weight: 500;
}
.user-avatar {
  width: 26px;
  height: 26px;
  background: var(--color-avatar-gradient);
  border-radius: var(--radius-full);
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 10px;
  font-weight: 600;
  overflow: hidden;
}
.user-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
.user-name {
  max-width: 120px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
</style>
