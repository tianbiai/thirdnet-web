import { defineStore } from 'pinia'
import { ref } from 'vue'
import { authApi } from '@/api/modules/manager/auth'
import { setToken, setRefreshToken, clearToken } from '@/utils/token'
import type { CurrentUserResponse } from '@/api/modules/manager/auth'
import type { RouteRecordRaw } from 'vue-router'
import { buildDynamicRoutes, wrapWithLayout } from '@/router/dynamic'
import router from '@/router'

export const useAuthStore = defineStore('auth', () => {
  const currentUser = ref<CurrentUserResponse | null>(null)
  const permissions = ref<string[]>([])
  const rawMenus = ref<CurrentUserResponse['menus']>([])
  const menuRoutes = ref<RouteRecordRaw[]>([])

  async function login(user_name: string, password: string) {
    const res = await authApi.login({ user_name, password })
    setToken(res.access_token)
    setRefreshToken(res.refresh_token)
  }

  async function loadUserInfo() {
    const res = await authApi.getCurrentUser()
    currentUser.value = res
    permissions.value = res.permissions || []
    rawMenus.value = res.menus || []

    const dynamicRoutes = buildDynamicRoutes(res.menus || [])
    const allRoutes = wrapWithLayout(dynamicRoutes)
    allRoutes.forEach((route) => router.addRoute(route))
    menuRoutes.value = allRoutes
  }

  async function logout() {
    try { await authApi.logout() } finally { resetState(); router.push('/login') }
  }

  function resetState() {
    currentUser.value = null
    permissions.value = []
    rawMenus.value = []
    menuRoutes.value = []
    clearToken()
  }

  function hasPermission(perm: string): boolean {
    if (currentUser.value?.user_name === 'admin') return true
    return permissions.value.includes(perm)
  }

  return { currentUser, permissions, rawMenus, menuRoutes, login, loadUserInfo, logout, resetState, hasPermission }
})
