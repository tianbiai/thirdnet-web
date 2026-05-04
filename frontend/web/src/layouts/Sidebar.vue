<script setup lang="ts">
import { computed, ref, reactive } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { authApi } from '@/api/modules/manager/auth'
import { MenuTypeEnum } from '@/api/types/enums'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'

defineProps<{ collapsed: boolean }>()

const route = useRoute()
const authStore = useAuthStore()

function handleLogout() {
  authStore.logout()
}

const changePwdVisible = ref(false)
const changePwdForm = reactive({
  old_password: '',
  new_password: '',
  confirm_password: '',
})
const changePwdRef = ref<FormInstance>()
const changePwdLoading = ref(false)

const passwordComplexityMsg = '密码不少于6位，且须包含数字、字母和符号'

function validatePasswordComplexity(_rule: unknown, value: string, callback: (err?: Error) => void) {
  if (!value) {
    callback(new Error('请输入新密码'))
    return
  }
  if (value.length < 6) {
    callback(new Error(passwordComplexityMsg))
    return
  }
  const hasLetter = /[a-zA-Z]/.test(value)
  const hasDigit = /\d/.test(value)
  const hasSymbol = /[^a-zA-Z0-9]/.test(value)
  if (!hasLetter || !hasDigit || !hasSymbol) {
    callback(new Error(passwordComplexityMsg))
    return
  }
  callback()
}

const changePwdRules = reactive<FormRules>({
  old_password: [{ required: true, message: '请输入旧密码', trigger: 'blur' }],
  new_password: [{ validator: validatePasswordComplexity, trigger: 'blur' }],
  confirm_password: [
    { required: true, message: '请确认新密码', trigger: 'blur' },
    {
      validator: (_rule, value, callback) => {
        if (value !== changePwdForm.new_password) callback(new Error('两次密码不一致'))
        else callback()
      },
      trigger: 'blur',
    },
  ],
})

function handleCommand(cmd: string) {
  if (cmd === 'logout') handleLogout()
  else if (cmd === 'changePassword') {
    changePwdForm.old_password = ''
    changePwdForm.new_password = ''
    changePwdForm.confirm_password = ''
    changePwdVisible.value = true
  }
}

async function submitChangePwd() {
  const valid = await changePwdRef.value?.validate().catch(() => false)
  if (!valid) return
  changePwdLoading.value = true
  try {
    await authApi.changePassword({
      old_password: changePwdForm.old_password,
      new_password: changePwdForm.new_password,
    })
    ElMessage.success('密码修改成功')
    changePwdVisible.value = false
  } finally {
    changePwdLoading.value = false
  }
}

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
      <el-menu :default-active="activeMenu" :default-openeds="openedMenus" :collapse="collapsed" :collapse-transition="false"  router>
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
    <el-dropdown v-if="!collapsed" trigger="click" @command="handleCommand" class="sidebar-user-dropdown">
      <div class="sidebar-user">
        <div class="sidebar-user-avatar">
          <img v-if="authStore.currentUser?.avatar" :src="authStore.currentUser.avatar" alt="" />
          <span v-else>{{ (authStore.currentUser?.nick_name || authStore.currentUser?.user_name || 'U')[0] }}</span>
        </div>
        <div class="sidebar-user-info">
          <div class="sidebar-user-name">{{ authStore.currentUser?.nick_name || authStore.currentUser?.user_name || '' }}</div>
          <div class="sidebar-user-role">{{ authStore.currentUser?.roles?.[0] || '普通用户' }}</div>
        </div>
        <el-icon class="sidebar-user-arrow"><ArrowRight /></el-icon>
      </div>
      <template #dropdown>
        <el-dropdown-menu>
          <el-dropdown-item command="changePassword">修改密码</el-dropdown-item>
          <el-dropdown-item command="logout" divided>退出登录</el-dropdown-item>
        </el-dropdown-menu>
      </template>
    </el-dropdown>
    <div v-else class="sidebar-user-collapsed">
      <el-dropdown trigger="click" @command="handleCommand">
        <div class="sidebar-user-avatar">
          <img v-if="authStore.currentUser?.avatar" :src="authStore.currentUser.avatar" alt="" />
          <span v-else>{{ (authStore.currentUser?.nick_name || authStore.currentUser?.user_name || 'U')[0] }}</span>
        </div>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item command="changePassword">修改密码</el-dropdown-item>
            <el-dropdown-item command="logout" divided>退出登录</el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
    </div>

    <el-dialog v-model="changePwdVisible" title="修改密码" width="420px" :close-on-click-modal="false" append-to-body>
      <el-form ref="changePwdRef" :model="changePwdForm" :rules="changePwdRules" label-width="80px">
        <el-form-item label="旧密码" prop="old_password">
          <el-input v-model="changePwdForm.old_password" type="password" show-password />
        </el-form-item>
        <el-form-item label="新密码" prop="new_password">
          <el-input v-model="changePwdForm.new_password" type="password" show-password />
        </el-form-item>
        <el-form-item label="确认密码" prop="confirm_password">
          <el-input v-model="changePwdForm.confirm_password" type="password" show-password />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="changePwdVisible = false">取消</el-button>
        <el-button type="primary" :loading="changePwdLoading" @click="submitChangePwd">确定</el-button>
      </template>
    </el-dialog>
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
  background-color: transparent;
  --el-menu-text-color: var(--color-sidebar-text);
  --el-menu-active-color: var(--color-sidebar-active-text);
  --el-menu-hover-bg-color: var(--color-sidebar-divider);
}
.sidebar :deep(.el-menu-item.is-active) {
  background: rgba(0, 113, 227, 0.25) !important; /* Element Plus el-menu 内联样式优先级高，需 !important */
  border-left: 3px solid var(--color-primary);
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
.sidebar-user-dropdown {
  width: 100%;
  display: block;
}
.sidebar-user-dropdown :deep(.sidebar-user) {
  width: 100%;
}
.sidebar-user-arrow {
  color: rgba(255, 255, 255, 0.3);
  font-size: 10px;
  margin-left: auto;
}
.sidebar-user-collapsed {
  padding: 10px 0;
  display: flex;
  justify-content: center;
  border-top: 1px solid var(--color-sidebar-divider);
  margin-top: auto;
  cursor: pointer;
}
</style>
