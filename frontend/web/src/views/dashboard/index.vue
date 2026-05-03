<script setup lang="ts">
import HelpBubble from '@/components/HelpBubble.vue'
</script>

<template>
  <div class="dashboard">
    <div class="page-header">
      <h2 class="page-title">首页</h2>
      <HelpBubble content="管理后台首页，展示系统概览和常用功能入口。" />
    </div>
    <div class="dashboard-cards">
      <el-row :gutter="16">
        <el-col :span="6">
          <div class="stat-card">
            <div class="stat-value">128</div>
            <div class="stat-label">用户总数</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-card">
            <div class="stat-value">8</div>
            <div class="stat-label">角色总数</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-card">
            <div class="stat-value">32</div>
            <div class="stat-label">菜单总数</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-card">
            <div class="stat-value">5</div>
            <div class="stat-label">部门总数</div>
          </div>
        </el-col>
      </el-row>
    </div>
  </div>
</template>

<style scoped>
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}
.page-title {
  font-size: 20px;
  font-weight: 600;
  color: #1d1d1f;
}
.dashboard-cards {
  margin-top: 8px;
}
.stat-card {
  background: #ffffff;
  border-radius: 8px;
  padding: 24px;
  text-align: center;
}
.stat-value {
  font-size: 32px;
  font-weight: 600;
  color: var(--el-color-primary);
}
.stat-label {
  font-size: 14px;
  color: rgba(0, 0, 0, 0.48);
  margin-top: 8px;
}
</style>
