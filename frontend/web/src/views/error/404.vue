<script setup lang="ts">
import { useRouter } from 'vue-router'

const router = useRouter()
</script>

<template>
  <div class="error-page">
    <div class="error-content">
      <h1 class="error-code">404</h1>
      <p class="error-text">页面不存在</p>
      <el-button type="primary" @click="router.push('/')">返回首页</el-button>
    </div>
  </div>
</template>

<style scoped>
.error-page {
  width: 100%;
  height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f5f5f7;
}
.error-content {
  text-align: center;
}
.error-code {
  font-size: 72px;
  font-weight: 600;
  color: #1d1d1f;
}
.error-text {
  font-size: 16px;
  color: rgba(0, 0, 0, 0.48);
  margin: 16px 0 32px;
}
</style>
