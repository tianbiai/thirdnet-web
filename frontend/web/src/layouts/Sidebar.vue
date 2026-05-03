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
</script>

<template>
  <div class="sidebar" :class="{ 'is-collapsed': collapsed }">
    <div class="sidebar-logo">
      <span v-if="!collapsed" class="logo-text">ThirdNet Admin</span>
      <span v-else class="logo-text-short">TN</span>
    </div>
    <el-scrollbar>
      <el-menu :default-active="activeMenu" :collapse="collapsed" :collapse-transition="false" background-color="#1d1d1f" text-color="#bfcbd9" active-text-color="#ffffff" router>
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
  </div>
</template>

<style scoped>
.sidebar {
  position: fixed;
  top: 0;
  left: 0;
  bottom: 0;
  width: 210px;
  background: #1d1d1f;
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
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
}
.logo-text {
  color: #ffffff;
  font-size: 16px;
  font-weight: 600;
  letter-spacing: -0.3px;
}
.logo-text-short {
  color: #ffffff;
  font-size: 18px;
  font-weight: 700;
}
.sidebar :deep(.el-menu) {
  border-right: none;
}
.sidebar :deep(.el-sub-menu__title:hover),
.sidebar :deep(.el-menu-item:hover) {
  background: rgba(255, 255, 255, 0.06) !important;
}
.sidebar :deep(.el-menu-item.is-active) {
  background: var(--el-color-primary) !important;
}
</style>
