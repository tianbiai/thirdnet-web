import { ref } from 'vue'
import { useDictStore } from '@/stores/dict'
import type { DictDataItem } from '@/api/modules/manager/dict'

export function useDict(dictType: string) {
  const dictStore = useDictStore()
  const data = ref<DictDataItem[]>([])
  const loading = ref(false)

  async function load() {
    loading.value = true
    try { data.value = await dictStore.getDict(dictType) }
    finally { loading.value = false }
  }

  load()

  return { data, loading, refresh: () => { dictStore.removeDict(dictType); load() } }
}
