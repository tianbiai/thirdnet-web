import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useAppStore = defineStore('app', () => {
  const sidebarCollapsed = ref(false)
  function toggleSidebar() { sidebarCollapsed.value = !sidebarCollapsed.value }

  const loadingMask = ref(false)
  function showLoading() { loadingMask.value = true }
  function hideLoading() { loadingMask.value = false }

  return { sidebarCollapsed, toggleSidebar, loadingMask, showLoading, hideLoading }
})
