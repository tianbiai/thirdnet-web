import type { RouteRecordRaw } from 'vue-router'
import type { CurrentUserResponse } from '@/api/modules/manager/auth'
import { MenuTypeEnum } from '@/api/types/enums'

const AdminLayout = () => import('@/layouts/AdminLayout.vue')
const modules = import.meta.glob('@/views/**/*.vue')

export function buildDynamicRoutes(menus: CurrentUserResponse['menus']): RouteRecordRaw[] {
  const routes: RouteRecordRaw[] = []
  for (const menu of menus) {
    if (menu.menu_type === MenuTypeEnum.Directory) {
      for (const child of menu.children || []) {
        const route = buildRoute(child)
        if (route) routes.push(route)
      }
    } else if (menu.menu_type === MenuTypeEnum.Menu) {
      const route = buildRoute(menu)
      if (route) routes.push(route)
    }
  }
  return routes
}

function buildRoute(menu: CurrentUserResponse['menus'][number]): RouteRecordRaw | null {
  if (!menu.component) return null
  const componentPath = `/src/views/${menu.component}.vue`
  const component = modules[componentPath]
  if (!component) return null
  const path = menu.path.startsWith('/') ? menu.path.slice(1) : menu.path
  return {
    path, name: `menu_${menu.id}`, component,
    meta: { title: menu.menu_name, icon: menu.icon, permissions: menu.permission ? [menu.permission] : [], keepAlive: true },
  }
}

export function wrapWithLayout(routes: RouteRecordRaw[]): RouteRecordRaw[] {
  const firstPath = routes.length > 0 ? `/${routes[0].path}` : '/404'
  return [
    {
      path: '/', component: AdminLayout, redirect: firstPath,
      children: routes,
    },
    { path: '/:pathMatch(.*)*', redirect: '/404' },
  ]
}
