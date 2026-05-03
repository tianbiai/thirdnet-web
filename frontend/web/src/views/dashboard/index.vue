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
            <div class="stat-card-header">
              <span class="stat-label">用户总数</span>
              <span class="stat-icon stat-icon--blue">👥</span>
            </div>
            <div class="stat-value">128</div>
            <div class="stat-trend stat-trend--up">↑ 12% 较上月</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-card">
            <div class="stat-card-header">
              <span class="stat-label">角色总数</span>
              <span class="stat-icon stat-icon--orange">🛡️</span>
            </div>
            <div class="stat-value">8</div>
            <div class="stat-trend">— 无变化</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-card">
            <div class="stat-card-header">
              <span class="stat-label">菜单总数</span>
              <span class="stat-icon stat-icon--green">📑</span>
            </div>
            <div class="stat-value">32</div>
            <div class="stat-trend stat-trend--up">↑ 3 本周新增</div>
          </div>
        </el-col>
        <el-col :span="6">
          <div class="stat-card">
            <div class="stat-card-header">
              <span class="stat-label">部门总数</span>
              <span class="stat-icon stat-icon--purple">🏢</span>
            </div>
            <div class="stat-value">5</div>
            <div class="stat-trend">— 无变化</div>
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
  margin-bottom: var(--space-lg);
}
.page-title {
  font-size: var(--font-title-size);
  font-weight: 700;
  color: var(--color-text-primary);
  letter-spacing: -0.02em;
}
.dashboard-cards {
  margin-top: var(--space-sm);
}
.stat-card {
  background: var(--color-bg-base);
  border-radius: var(--radius-lg);
  padding: 20px;
  box-shadow: var(--shadow-sm);
}
.stat-card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 14px;
}
.stat-label {
  font-size: 10px;
  color: var(--color-text-muted);
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.04em;
}
.stat-icon {
  width: 28px;
  height: 28px;
  border-radius: var(--radius-md);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
}
.stat-icon--blue { background: rgba(0, 113, 227, 0.08); }
.stat-icon--orange { background: rgba(255, 149, 0, 0.08); }
.stat-icon--green { background: rgba(52, 199, 89, 0.08); }
.stat-icon--purple { background: rgba(175, 82, 222, 0.08); }
.stat-value {
  font-size: var(--font-display-size);
  font-weight: 700;
  color: var(--color-text-primary);
  letter-spacing: -0.03em;
}
.stat-trend {
  font-size: 10px;
  color: var(--color-text-secondary);
  margin-top: 6px;
}
.stat-trend--up {
  color: var(--color-success);
}
</style>
