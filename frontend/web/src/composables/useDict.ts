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

  function formatLabel(value: number | string) {
    return data.value.find((d) => d.dict_value === String(value))?.dict_label || String(value)
  }

  load()

  return { data, loading, formatLabel, refresh: () => { dictStore.removeDict(dictType); load() } }
}
