import type { Directive } from 'vue'
import { useAuthStore } from '@/stores/auth'

export const permission: Directive<HTMLElement, string[]> = {
  mounted(el, binding) {
    const authStore = useAuthStore()
    const requiredPerms = binding.value
    if (!requiredPerms || requiredPerms.length === 0) return
    if (authStore.currentUser?.user_name === 'admin') return
    if (!requiredPerms.some((p) => authStore.permissions.includes(p))) {
      el.parentNode?.removeChild(el)
    }
  },
}
