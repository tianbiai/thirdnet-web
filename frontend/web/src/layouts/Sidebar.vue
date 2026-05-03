<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { MenuTypeEnum } from '@/api/types/enums'

defineProps<{ collapsed: boolean }>()

const route = useRoute()
const authStore = useAuthStore()

interface MenuItem {
  path: string
  title: string
  icon: string
  children?: MenuItem[]
}

const menuItems = computed<MenuItem[]>(() => {
  return (authStore.rawMenus || [])
    .filter((m) => m.menu_type === MenuTypeEnum.Directory && m.children?.length)
    .sort((a, b) => a.order_num - b.order_num)
    .map((dir) => ({
      path: dir.path,
      title: dir.menu_name,
      icon: dir.icon,
      children: (dir.children || [])
        .filter((c) => c.menu_type === MenuTypeEnum.Menu)
        .sort((a, b) => a.order_num - b.order_num)
        .map((c) => ({
          path: c.path,
          title: c.menu_name,
          icon: c.icon,
        })),
    }))
})

const activeMenu = computed(() => route.path)
const openedMenus = computed(() => menuItems.value.map((m) => m.path))
</script>

<template>
  <div class="sidebar" :class="{ 'is-collapsed': collapsed }">
    <div class="sidebar-logo">
      <div class="logo-icon">T</div>
      <span v-if="!collapsed" class="logo-text">ThirdNet</span>
      <span v-else class="logo-text-short">TN</span>
    </div>
    <div class="sidebar-divider" />
    <el-scrollbar>
      <el-menu :default-active="activeMenu" :default-openeds="openedMenus" :collapse="collapsed" :collapse-transition="false" background-color="#1a1a2e" text-color="rgba(255,255,255,0.45)" active-text-color="#ffffff" router>
        <template v-for="menu in menuItems" :key="menu.path">
          <el-sub-menu v-if="menu.children?.length" :index="menu.path">
            <template #title>
              <el-icon><component :is="menu.icon" /></el-icon>
              <span>{{ menu.title }}</span>
            </template>
            <el-menu-item v-for="child in menu.children" :key="child.path" :index="child.path">
              <el-icon><component :is="child.icon" /></el-icon>
              <template #title>{{ child.title }}</template>
            </el-menu-item>
          </el-sub-menu>
          <el-menu-item v-else :index="menu.path">
            <el-icon><component :is="menu.icon" /></el-icon>
            <template #title>{{ menu.title }}</template>
          </el-menu-item>
        </template>
      </el-menu>
    </el-scrollbar>
    <div v-if="!collapsed" class="sidebar-user">
      <div class="sidebar-user-avatar">
        <img v-if="authStore.currentUser?.avatar" :src="authStore.currentUser.avatar" alt="" />
        <span v-else>{{ (authStore.currentUser?.nick_name || authStore.currentUser?.user_name || 'U')[0] }}</span>
      </div>
      <div class="sidebar-user-info">
        <div class="sidebar-user-name">{{ authStore.currentUser?.nick_name || authStore.currentUser?.user_name || '' }}</div>
        <div class="sidebar-user-role">{{ authStore.currentUser?.roles?.[0] || '普通用户' }}</div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.sidebar {
  position: fixed;
  top: 0;
  left: 0;
  bottom: 0;
  width: 210px;
  background: var(--color-sidebar-bg);
  transition: width 0.28s ease;
  z-index: 1001;
  display: flex;
  flex-direction: column;
}
.sidebar.is-collapsed {
  width: 64px;
}
.sidebar-logo {
  height: 48px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  padding: 0 16px;
}
.logo-icon {
  width: 28px;
  height: 28px;
  background: var(--color-primary-gradient);
  border-radius: var(--radius-md);
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 12px;
  font-weight: 700;
  flex-shrink: 0;
}
.sidebar.is-collapsed .sidebar-logo {
  justify-content: center;
  padding: 0;
}
.logo-text {
  color: #ffffff;
  font-size: 13px;
  font-weight: 600;
  letter-spacing: -0.01em;
  white-space: nowrap;
}
.logo-text-short {
  color: #ffffff;
  font-size: 18px;
  font-weight: 700;
}
.sidebar-divider {
  height: 1px;
  margin: 0 12px;
  background: var(--color-sidebar-divider);
}
.sidebar :deep(.el-menu) {
  border-right: none;
  --el-menu-hover-bg-color: var(--color-sidebar-divider);
}
.sidebar :deep(.el-menu-item.is-active) {
  background: rgba(0, 113, 227, 0.2) !important; /* Element Plus el-menu 内联样式优先级高，需 !important */
  border-left: 2px solid var(--color-primary);
}
.sidebar-user {
  padding: 10px 12px;
  border-top: 1px solid var(--color-sidebar-divider);
  display: flex;
  align-items: center;
  gap: 8px;
  margin-top: auto;
}
.sidebar-user-avatar {
  width: 28px;
  height: 28px;
  background: var(--color-avatar-gradient);
  border-radius: var(--radius-full);
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 11px;
  font-weight: 600;
  flex-shrink: 0;
  overflow: hidden;
}
.sidebar-user-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
.sidebar-user-info {
  min-width: 0;
}
.sidebar-user-name {
  color: rgba(255, 255, 255, 0.85);
  font-size: 12px;
  font-weight: 500;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.sidebar-user-role {
  color: rgba(255, 255, 255, 0.3);
  font-size: 10px;
}
</style>
