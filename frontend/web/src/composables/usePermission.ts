import { useAuthStore } from '@/stores/auth'

export function usePermission() {
  const authStore = useAuthStore()
  function hasPermi(permission: string): boolean { return authStore.hasPermission(permission) }
  function hasPermiOr(permissions: string[]): boolean {
    if (authStore.currentUser?.user_name === 'admin') return true
    return permissions.some((p) => authStore.permissions.includes(p))
  }
  return { hasPermi, hasPermiOr }
}
