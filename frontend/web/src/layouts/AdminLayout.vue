<script setup lang="ts">
import { useAppStore } from '@/stores/app'
import Sidebar from './Sidebar.vue'
import Navbar from './Navbar.vue'
import TagsView from './TagsView.vue'

const appStore = useAppStore()
</script>

<template>
  <div class="admin-layout">
    <Sidebar :collapsed="appStore.sidebarCollapsed" />
    <div class="admin-main" :class="{ 'sidebar-collapsed': appStore.sidebarCollapsed }">
      <Navbar @toggle-sidebar="appStore.toggleSidebar" />
      <TagsView />
      <div class="admin-content">
        <router-view v-slot="{ Component, route }">
          <keep-alive>
            <component :is="Component" :key="route.path" />
          </keep-alive>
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
  background: #f0f2f5;
}
</style>
