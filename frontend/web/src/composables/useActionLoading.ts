import { ref } from 'vue'

export function useActionLoading() {
  const actionLoading = ref<string | null>(null)

  function isLoading(key: string) {
    return actionLoading.value === key
  }

  function isAnyLoading() {
    return !!actionLoading.value
  }

  async function withLoading<T>(key: string, fn: () => Promise<T>): Promise<T | undefined> {
    if (actionLoading.value) return
    actionLoading.value = key
    try {
      return await fn()
    } finally {
      actionLoading.value = null
    }
  }

  return { actionLoading, isLoading, isAnyLoading, withLoading }
}
