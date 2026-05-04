<script setup lang="ts">
import { useAppStore } from '@/stores/app'

const appStore = useAppStore()
</script>

<template>
  <!-- 放在 router-view 外面，跨路由持久化 -->
  <transition name="mask-fade">
    <div v-if="appStore.loadingMask" class="app-loading-mask">
      <div class="app-loading-spinner" />
      <p class="app-loading-text">正在加载系统资源…</p>
    </div>
  </transition>

  <router-view v-slot="{ Component }">
    <transition name="layout-fade" mode="out-in">
      <component :is="Component" />
    </transition>
  </router-view>
</template>
