import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { RouteLocationNormalizedGeneric } from 'vue-router'

export interface TagView {
  path: string
  name: string
  title: string
  icon?: string
  affix?: boolean
}

export const useTagsViewStore = defineStore('tagsView', () => {
  const visitedViews = ref<TagView[]>([
    { path: '/dashboard', name: 'Dashboard', title: '首页', icon: 'HomeFilled', affix: true },
  ])
  const activePath = ref('/dashboard')

  function addView(route: RouteLocationNormalizedGeneric) {
    if (route.path === '/login' || route.path === '/404' || route.path.startsWith('/redirect/')) return
    if (!visitedViews.value.find((v) => v.path === route.path)) {
      visitedViews.value.push({
        path: route.path,
        name: (route.name as string) || route.path,
        title: (route.meta?.title as string) || route.path,
        icon: route.meta?.icon as string,
        affix: route.meta?.affix as boolean,
      })
    }
    activePath.value = route.path
  }

  function removeView(path: string) {
    const idx = visitedViews.value.findIndex((v) => v.path === path)
    if (idx === -1) return null
    visitedViews.value.splice(idx, 1)
    if (activePath.value === path) {
      const next = visitedViews.value[idx] || visitedViews.value[idx - 1]
      activePath.value = next?.path || '/dashboard'
    }
    return activePath.value
  }

  function removeOthers(path: string) {
    visitedViews.value = visitedViews.value.filter((v) => v.affix || v.path === path)
    if (!visitedViews.value.find((v) => v.path === activePath.value)) activePath.value = path
  }

  function removeAll() {
    visitedViews.value = visitedViews.value.filter((v) => v.affix)
    activePath.value = '/dashboard'
  }

  return { visitedViews, activePath, addView, removeView, removeOthers, removeAll }
})
