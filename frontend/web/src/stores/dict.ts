import { defineStore } from 'pinia'
import { ref } from 'vue'
import { dictApi } from '@/api/modules/manager/dict'
import type { DictDataItem } from '@/api/modules/manager/dict'

export const useDictStore = defineStore('dict', () => {
  const dictMap = ref<Record<string, DictDataItem[]>>({})

  async function getDict(dictType: string): Promise<DictDataItem[]> {
    if (dictMap.value[dictType]) return dictMap.value[dictType]
    const data = await dictApi.getDataByType(dictType)
    dictMap.value[dictType] = data
    return data
  }

  function removeDict(dictType: string) { delete dictMap.value[dictType] }

  return { dictMap, getDict, removeDict }
})
