<script setup lang="ts">
import { onMounted } from 'vue'
import { useAppStore } from '@/stores/app'
import { useAuthStore } from '@/stores/auth'
import Sidebar from './Sidebar.vue'
import Navbar from './Navbar.vue'
import TagsView from './TagsView.vue'

const appStore = useAppStore()
const authStore = useAuthStore()

onMounted(async () => {
  try {
    if (!authStore.currentUser) {
      await authStore.loadUserInfo()
    }
  } finally {
    appStore.hideLoading()
  }
})
</script>

<template>
  <div class="admin-layout">
    <Sidebar :collapsed="appStore.sidebarCollapsed" />
    <div class="admin-main" :class="{ 'sidebar-collapsed': appStore.sidebarCollapsed }">
      <Navbar @toggle-sidebar="appStore.toggleSidebar" />
      <TagsView />
      <div class="admin-content">
        <router-view v-slot="{ Component, route }">
          <transition name="page-fade" mode="out-in">
            <keep-alive>
              <component :is="Component" :key="route.path" />
            </keep-alive>
          </transition>
        </router-view>
      </div>
    </div>
  </div>
</template>

<style scoped>
.admin-layout {
  display: flex;
  width: 100%;
  height: 100vh;
  overflow: hidden;
}
.admin-main {
  flex: 1;
  display: flex;
  flex-direction: column;
  min-width: 0;
  margin-left: 210px;
  transition: margin-left 0.28s ease;
}
.admin-main.sidebar-collapsed {
  margin-left: 64px;
}
.admin-content {
  flex: 1;
  padding: 16px;
  overflow-y: auto;
  overflow-x: hidden;
  position: relative;
  background: var(--color-bg-page);
}
</style>
