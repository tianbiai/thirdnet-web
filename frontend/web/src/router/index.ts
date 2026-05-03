import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import NProgress from 'nprogress'
import 'nprogress/nprogress.css'
import { getToken } from '@/utils/token'
import { useAuthStore } from '@/stores/auth'

NProgress.configure({ showSpinner: false })

const staticRoutes: RouteRecordRaw[] = [
  { path: '/login', name: 'Login', component: () => import('@/views/login/index.vue'), meta: { title: '登录' } },
  { path: '/redirect', component: () => import('@/layouts/AdminLayout.vue'), children: [{ path: '/redirect/:path(.*)', component: () => import('@/views/redirect/index.vue') }] },
  { path: '/404', name: 'NotFound', component: () => import('@/views/error/404.vue'), meta: { title: '404' } },
]

const router = createRouter({ history: createWebHistory(), routes: staticRoutes })
const whiteList = ['/login']

router.beforeEach(async (to, _from, next) => {
  NProgress.start()
  const token = getToken()
  if (token) {
    if (to.path === '/login') { next('/') }
    else {
      const authStore = useAuthStore()
      if (authStore.menuRoutes.length > 0) { next() }
      else {
        try { await authStore.loadUserInfo(); next({ ...to, replace: true }) }
        catch { authStore.resetState(); next(`/login?redirect=${to.path}`) }
      }
    }
  } else {
    if (whiteList.includes(to.path)) { next() } else { next(`/login?redirect=${to.path}`) }
  }
})

router.afterEach(() => { NProgress.done() })

export default router
