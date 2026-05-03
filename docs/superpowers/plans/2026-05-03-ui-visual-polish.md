# UI 视觉精致化实现计划

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 对 ThirdNet Admin 管理后台进行 Apple 精致风视觉优化，提升设计令牌体系、框架组件、仪表盘和登录页的视觉质量。

**Architecture:** 在 `variables.css` 中建立 CSS 自定义属性设计令牌，然后逐个组件替换硬编码值。每个 Task 修改一个文件，独立可验证。无新增文件，无新增依赖。

**Tech Stack:** Vue 3 + Element Plus + CSS Custom Properties

**Spec:** `docs/superpowers/specs/2026-05-03-ui-visual-polish-design.md`

---

## Chunk 1: 设计令牌 + 侧边栏 + 导航栏

### Task 1: 建立设计令牌体系

**Files:**
- Modify: `frontend/web/src/styles/variables.css`

- [ ] **Step 1: 追加设计令牌到 variables.css**

将现有文件从 6 行扩展为完整的设计令牌体系。保留已有的 `--el-color-primary` 和 `--el-border-radius-base` 覆写。

```css
:root {
  /* Element Plus overrides */
  --el-color-primary: #0071e3;
  --el-border-radius-base: 8px;

  /* ── 品牌色 ── */
  --color-primary: #0071e3;
  --color-primary-light: rgba(0, 113, 227, 0.1);
  --color-primary-gradient: linear-gradient(135deg, #0071e3, #00a8ff);
  --color-avatar-gradient: linear-gradient(135deg, #667eea, #764ba2);

  /* ── 表面色 ── */
  --color-bg-base: #ffffff;
  --color-bg-page: #f5f5f7;

  /* ── 侧边栏 ── */
  --color-sidebar-bg: linear-gradient(180deg, #1a1a2e, #16162a);
  --color-sidebar-text: rgba(255, 255, 255, 0.45);
  --color-sidebar-active-text: #ffffff;
  --color-sidebar-divider: rgba(255, 255, 255, 0.06);

  /* ── 文字色 ── */
  --color-text-primary: #1d1d1f;
  --color-text-secondary: #86868b;
  --color-text-muted: rgba(0, 0, 0, 0.25);

  /* ── 状态色 ── */
  --color-success: #34c759;
  --color-warning: #ff9500;
  --color-danger: #ff3b30;

  /* ── 边框/分隔 ── */
  --color-border: rgba(0, 0, 0, 0.06);
  --color-divider: rgba(0, 0, 0, 0.08);

  /* ── 间距 ── */
  --space-xs: 4px;
  --space-sm: 8px;
  --space-md: 16px;
  --space-lg: 24px;
  --space-xl: 32px;

  /* ── 阴影 ── */
  --shadow-sm: 0 1px 3px rgba(0, 0, 0, 0.04);
  --shadow-md: 0 4px 12px rgba(0, 0, 0, 0.08);
  --shadow-lg: 0 8px 24px rgba(0, 0, 0, 0.12);

  /* ── 圆角 ── */
  --radius-sm: 4px;
  --radius-md: 8px;
  --radius-lg: 12px;
  --radius-full: 50%;

  /* ── 字体 ── */
  --font-display-size: 30px;
  --font-display-weight: 700;
  --font-display-line-height: 1.2;
  --font-title-size: 17px;
  --font-title-weight: 700;
  --font-title-line-height: 1.3;
  --font-body-size: 14px;
  --font-body-weight: 400;
  --font-body-line-height: 1.5;
  --font-caption-size: 12px;
  --font-caption-weight: 400;
  --font-caption-line-height: 1.4;
}
```

- [ ] **Step 2: 验证构建通过**

Run: `cd frontend/web && npm run build`
Expected: 构建成功，无错误

- [ ] **Step 3: 提交**

```bash
git add frontend/web/src/styles/variables.css
git commit -m "feat(ui): 建立设计令牌体系（色彩、间距、阴影、圆角、字体）"
```

---

### Task 2: 侧边栏视觉优化

**Files:**
- Modify: `frontend/web/src/layouts/Sidebar.vue`

- [ ] **Step 1: 更新侧边栏模板 — Logo 区域 + 底部用户信息**

替换 `<template>` 部分（第 42-67 行）。改动：
1. Logo 图标从纯文本改为渐变圆角方块 + 首字母
2. Logo 文字从 "ThirdNet Admin" 改为 "ThirdNet"
3. 新增底部用户信息区（展开时显示）
4. `el-menu` 的 `background-color` 改为 `#1a1a2e`，`text-color` 改为 `rgba(255,255,255,0.45)`

```vue
<template>
  <div class="sidebar" :class="{ 'is-collapsed': collapsed }">
    <div class="sidebar-logo">
      <div class="logo-icon">T</div>
      <span v-if="!collapsed" class="logo-text">ThirdNet</span>
      <span v-else class="logo-text-short">TN</span>
    </div>
    <div class="sidebar-divider" />
    <el-scrollbar>
      <el-menu :default-active="activeMenu" :collapse="collapsed" :collapse-transition="false" background-color="#1a1a2e" text-color="rgba(255,255,255,0.45)" active-text-color="#ffffff" router>
        <template v-for="menu in menuItems" :key="menu.path">
          <el-sub-menu v-if="menu.children?.length" :index="menu.path">
            <template #title>
              <el-icon><component :is="menu.icon" /></el-icon>
              <span>{{ menu.title }}</span>
            </template>
            <el-menu-item v-for="child in menu.children" :key="child.path" :index="child.path">
              <el-icon><component :is="child.icon" /></el-icon>
              <template #title>{{ child.title }}</template>
            </el-menu-item>
          </el-sub-menu>
          <el-menu-item v-else :index="menu.path">
            <el-icon><component :is="menu.icon" /></el-icon>
            <template #title>{{ menu.title }}</template>
          </el-menu-item>
        </template>
      </el-menu>
    </el-scrollbar>
    <div v-if="!collapsed" class="sidebar-user">
      <div class="sidebar-user-avatar">
        <img v-if="authStore.currentUser?.avatar" :src="authStore.currentUser.avatar" alt="" />
        <span v-else>{{ (authStore.currentUser?.nick_name || authStore.currentUser?.user_name || 'U')[0] }}</span>
      </div>
      <div class="sidebar-user-info">
        <div class="sidebar-user-name">{{ authStore.currentUser?.nick_name || authStore.currentUser?.user_name || '' }}</div>
        <div class="sidebar-user-role">{{ authStore.currentUser?.roles?.[0] || '普通用户' }}</div>
      </div>
    </div>
  </div>
</template>
```

- [ ] **Step 2: 更新侧边栏样式**

替换 `<style scoped>` 部分（第 70-114 行）。改动：
1. 底色改为 `var(--color-sidebar-bg)` 渐变
2. Logo 区改为 flex + gap 布局，新增 `.logo-icon` 渐变圆角方块
3. 分隔线颜色统一为 `var(--color-sidebar-divider)`
4. 激活项：半透明蓝背景 + 左侧 2px 蓝色指示条，去掉 `!important`
5. hover 背景改为 `var(--color-sidebar-divider)`
6. 新增 `.sidebar-user` 底部用户信息区样式
7. 折叠时隐藏用户信息区（通过 `v-if="!collapsed"` 已处理）

```css
.sidebar {
  position: fixed;
  top: 0;
  left: 0;
  bottom: 0;
  width: 210px;
  background: var(--color-sidebar-bg);
  transition: width 0.28s ease;
  z-index: 1001;
  display: flex;
  flex-direction: column;
}
.sidebar.is-collapsed {
  width: 64px;
}
.sidebar-logo {
  height: 48px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  padding: 0 16px;
}
.logo-icon {
  width: 28px;
  height: 28px;
  background: var(--color-primary-gradient);
  border-radius: var(--radius-md);
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 12px;
  font-weight: 700;
  flex-shrink: 0;
}
.sidebar.is-collapsed .sidebar-logo {
  justify-content: center;
  padding: 0;
}
.logo-text {
  color: #ffffff;
  font-size: 13px;
  font-weight: 600;
  letter-spacing: -0.01em;
  white-space: nowrap;
}
.logo-text-short {
  color: #ffffff;
  font-size: 18px;
  font-weight: 700;
}
.sidebar-divider {
  height: 1px;
  margin: 0 12px;
  background: var(--color-sidebar-divider);
}
.sidebar :deep(.el-menu) {
  border-right: none;
  --el-menu-hover-bg-color: var(--color-sidebar-divider);
}
.sidebar :deep(.el-menu-item.is-active) {
  background: rgba(0, 113, 227, 0.2) !important; /* Element Plus el-menu 内联样式优先级高，需 !important */
  border-left: 2px solid var(--color-primary);
}
.sidebar-user {
  padding: 10px 12px;
  border-top: 1px solid var(--color-sidebar-divider);
  display: flex;
  align-items: center;
  gap: 8px;
  margin-top: auto;
}
.sidebar-user-avatar {
  width: 28px;
  height: 28px;
  background: var(--color-avatar-gradient);
  border-radius: var(--radius-full);
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 11px;
  font-weight: 600;
  flex-shrink: 0;
  overflow: hidden;
}
.sidebar-user-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
.sidebar-user-info {
  min-width: 0;
}
.sidebar-user-name {
  color: rgba(255, 255, 255, 0.85);
  font-size: 12px;
  font-weight: 500;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.sidebar-user-role {
  color: rgba(255, 255, 255, 0.3);
  font-size: 10px;
}
```

- [ ] **Step 3: 启动开发服务器验证**

Run: `cd frontend/web && npm run dev`
Expected: 侧边栏背景为微渐变深色，Logo 有渐变圆角方块，底部显示用户信息，激活菜单项有左侧蓝色指示条

- [ ] **Step 4: 提交**

```bash
git add frontend/web/src/layouts/Sidebar.vue
git commit -m "feat(ui): 侧边栏视觉优化 — 渐变底色、Logo升级、激活指示条、底部用户信息区"
```

---

### Task 3: 导航栏视觉优化

**Files:**
- Modify: `frontend/web/src/layouts/Navbar.vue`

- [ ] **Step 1: 更新导航栏模板 — 面包屑 + 图标占位**

替换 `<template>` 部分（第 22-46 行）。改动：
1. 左侧：汉堡 + 竖分隔线 + 当前路由标题（面包屑占位）
2. 右侧：通知图标 + 设置图标 + 竖分隔线 + 渐变头像 + 用户名

```vue
<template>
  <div class="navbar">
    <div class="navbar-left">
      <el-icon class="hamburger" @click="emit('toggle-sidebar')">
        <Fold v-if="!appStore.sidebarCollapsed" />
        <Expand v-else />
      </el-icon>
      <span class="navbar-separator" />
      <span v-if="currentTitle" class="navbar-breadcrumb">{{ currentTitle }}</span>
    </div>
    <div class="navbar-right">
      <el-icon class="navbar-icon"><Bell /></el-icon>
      <el-icon class="navbar-icon"><Setting /></el-icon>
      <span class="navbar-separator" />
      <el-dropdown trigger="click" @command="handleCommand">
        <span class="user-info">
          <span class="user-avatar">
            <img v-if="authStore.currentUser?.avatar" :src="authStore.currentUser.avatar" alt="" />
            <span v-else>{{ (authStore.currentUser?.nick_name || authStore.currentUser?.user_name || 'U')[0] }}</span>
          </span>
          <span class="user-name">{{ authStore.currentUser?.nick_name || authStore.currentUser?.user_name || '' }}</span>
          <el-icon class="el-icon--right"><ArrowDown /></el-icon>
        </span>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item command="dashboard">首页</el-dropdown-item>
            <el-dropdown-item command="logout" divided>退出登录</el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
    </div>
  </div>
</template>
```

- [ ] **Step 2: 更新 script — 添加面包屑计算属性**

在 `<script setup>` 中（第 1-19 行），添加 `useRoute` 的 `meta.title` 计算属性：

```ts
import { computed } from 'vue'  // 新增

const route = useRoute()  // 已有 useRouter，需要也导入 useRoute

const currentTitle = computed(() => {
  const title = route.meta?.title as string | undefined
  return title || ''
})
```

完整 script 更新为：

```ts
<script setup lang="ts">
import { computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useAppStore } from '@/stores/app'

const emit = defineEmits<{ 'toggle-sidebar': [] }>()

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()
const appStore = useAppStore()

const currentTitle = computed(() => (route.meta?.title as string) || '')

function handleLogout() {
  authStore.logout()
}

function handleCommand(command: string) {
  if (command === 'logout') handleLogout()
  else if (command === 'dashboard') router.push('/dashboard')
}
</script>
```

- [ ] **Step 3: 更新导航栏样式**

替换 `<style scoped>` 部分（第 48-81 行）：

```css
.navbar {
  height: 48px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 20px;
  background: rgba(255, 255, 255, 0.72);
  backdrop-filter: blur(20px);
  -webkit-backdrop-filter: blur(20px);
  border-bottom: 1px solid var(--color-border);
}
.navbar-left {
  display: flex;
  align-items: center;
  gap: 10px;
}
.hamburger {
  font-size: 20px;
  cursor: pointer;
  color: var(--color-text-primary);
  transition: color 0.2s;
}
.hamburger:hover {
  color: var(--color-primary);
}
.navbar-separator {
  width: 1px;
  height: 14px;
  background: var(--color-divider);
}
.navbar-breadcrumb {
  font-size: 12px;
  color: rgba(0, 0, 0, 0.35);
}
.navbar-right {
  display: flex;
  align-items: center;
  gap: 14px;
}
.navbar-icon {
  font-size: 16px;
  color: rgba(0, 0, 0, 0.35);
  cursor: default;
}
.user-info {
  display: flex;
  align-items: center;
  gap: 6px;
  cursor: pointer;
  font-size: 11px;
  color: var(--color-text-primary);
  font-weight: 500;
}
.user-avatar {
  width: 26px;
  height: 26px;
  background: var(--color-avatar-gradient);
  border-radius: var(--radius-full);
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 10px;
  font-weight: 600;
  overflow: hidden;
}
.user-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
.user-name {
  max-width: 120px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
```

- [ ] **Step 4: 启动开发服务器验证**

Run: `cd frontend/web && npm run dev`
Expected: 导航栏有毛玻璃半透明效果，左侧显示面包屑标题，右侧有通知/设置图标和渐变头像

- [ ] **Step 5: 提交**

```bash
git add frontend/web/src/layouts/Navbar.vue
git commit -m "feat(ui): 导航栏视觉优化 — 毛玻璃效果、面包屑、通知/设置图标、渐变头像"
```

---

## Chunk 2: 标签栏 + 仪表盘 + 登录页

### Task 4: 标签栏视觉优化

**Files:**
- Modify: `frontend/web/src/layouts/TagsView.vue`

- [ ] **Step 1: 更新标签栏样式**

仅修改 `<style scoped>` 部分（第 39-84 行）。模板不需要改动。改动：
1. 背景加微毛玻璃 + 半透明
2. 边框色统一
3. 非激活标签背景和文字色柔和化
4. 激活标签加 font-weight 500
5. 关闭按钮降低不透明度
6. 圆角改为 4px

```css
.tags-view {
  height: 34px;
  background: rgba(255, 255, 255, 0.5);
  backdrop-filter: blur(10px);
  -webkit-backdrop-filter: blur(10px);
  border-bottom: 1px solid rgba(0, 0, 0, 0.04);
}
.tags-view-inner {
  display: flex;
  align-items: center;
  height: 34px;
  padding: 0 var(--space-md);
  gap: 6px;
}
.tag-item {
  display: flex;
  align-items: center;
  gap: 4px;
  height: 26px;
  padding: 0 12px;
  font-size: 12px;
  color: rgba(0, 0, 0, 0.55);
  background: rgba(0, 0, 0, 0.04);
  border-radius: var(--radius-sm);
  cursor: pointer;
  white-space: nowrap;
  transition: all 0.2s ease;
}
.tag-item:hover {
  color: var(--color-primary);
}
.tag-item.active {
  color: #ffffff;
  background: var(--color-primary);
  font-weight: 500;
}
.tag-close {
  font-size: 12px;
  border-radius: 50%;
  opacity: 0.4;
  transition: opacity 0.2s, background 0.2s;
}
.tag-item:hover .tag-close {
  opacity: 1;
}
.tag-close:hover {
  background: rgba(0, 0, 0, 0.12);
}
.tag-item.active .tag-close {
  opacity: 0.7;
}
.tag-item.active .tag-close:hover {
  opacity: 1;
  background: rgba(255, 255, 255, 0.3);
}
```

- [ ] **Step 2: 启动开发服务器验证**

Run: `cd frontend/web && npm run dev`
Expected: 标签栏有半透明毛玻璃效果，非激活标签更柔和，关闭按钮默认半透明 hover 时显现

- [ ] **Step 3: 提交**

```bash
git add frontend/web/src/layouts/TagsView.vue
git commit -m "feat(ui): 标签栏视觉优化 — 毛玻璃效果、柔和配色、关闭按钮交互优化"
```

---

### Task 5: 仪表盘页面视觉优化

**Files:**
- Modify: `frontend/web/src/views/dashboard/index.vue`

- [ ] **Step 1: 更新仪表盘模板 — 重构统计卡片**

替换整个 `<template>` 部分（第 5-39 行）。改动：
1. 卡片改为 flex 布局（标签+图标上下分区）
2. 新增右上角彩色图标
3. 新增趋势指示行

```vue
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
```

- [ ] **Step 2: 更新仪表盘样式**

替换 `<style scoped>` 部分（第 42-73 行）：

```css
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
```

- [ ] **Step 3: 启动开发服务器验证**

Run: `cd frontend/web && npm run dev`
Expected: 统计卡片有圆角+微阴影，右上角有彩色图标，数字更大更醒目，底部有趋势指示

- [ ] **Step 4: 提交**

```bash
git add frontend/web/src/views/dashboard/index.vue
git commit -m "feat(ui): 仪表盘视觉优化 — 卡片圆角阴影、彩色图标、趋势指示器"
```

---

### Task 6: 登录页视觉优化

**Files:**
- Modify: `frontend/web/src/views/login/index.vue`

> **注意**: 登录页根元素 class 是 `.login-page`（非 `.login-container`）。

- [ ] **Step 1: 用 CSS 变量替换 `:deep()` 选择器**

在 `.login-page` 选择器下添加 Element Plus CSS 变量覆写，替换部分 `:deep()` 选择器。

在 `.login-page` 的样式块内（第 161 行之后），添加 CSS 变量：

```css
.login-page {
  /* ... 保留现有样式 ... */

  /* Element Plus 输入框覆写（替代 :deep()） */
  --el-input-bg-color: rgba(255, 255, 255, 0.05);
  --el-input-border-color: rgba(255, 255, 255, 0.08);
  --el-input-text-color: rgba(255, 255, 255, 0.85);
  --el-input-placeholder-color: rgba(255, 255, 255, 0.25);
}
```

然后删除以下可被 CSS 变量替代的 `:deep()` 规则：
- `.login-form :deep(.el-input__wrapper)` — 仅保留 `border-radius` 和 `padding` 及 `transition`（CSS 变量无法控制）
- `.login-form :deep(.el-input__inner)` — 删除整条（颜色已由 `--el-input-text-color` 覆盖）
- `.login-form :deep(.el-input__inner::placeholder)` — 删除整条（已由 `--el-input-placeholder-color` 覆盖）

保留以下 `:deep()` 规则并添加注释说明：
```css
/* 以下 :deep() 选择器因 Element Plus CSS 变量无法覆盖而保留 */
.login-form :deep(.el-input__wrapper) {
  border-radius: 10px;
  padding: 4px 12px;
  transition: box-shadow 0.25s ease, background 0.25s ease;
}
.login-form :deep(.el-input__wrapper:hover) {
  background: rgba(255, 255, 255, 0.07);
  box-shadow: 0 0 0 1px rgba(255, 255, 255, 0.15) inset;
}
.login-form :deep(.el-input__wrapper.is-focus) {
  background: rgba(255, 255, 255, 0.07);
  box-shadow: 0 0 0 1px rgba(0, 170, 255, 0.5) inset, 0 0 16px rgba(0, 170, 255, 0.08);
}
.login-form :deep(.el-input__prefix .el-icon) {
  color: rgba(255, 255, 255, 0.3);
}
.login-form :deep(.el-input__suffix .el-icon) {
  color: rgba(255, 255, 255, 0.3);
}
```

- [ ] **Step 2: 更新登录卡片响应式宽度**

修改 `.login-card` 样式。将固定 `width: 420px` 改为响应式：

```css
.login-card {
  width: min(420px, 90vw);
  /* ... 保留其余属性不变 ... */
}
```

- [ ] **Step 3: 添加小屏幕内边距适配**

在 `<style scoped>` 末尾追加：

```css
@media (max-width: 480px) {
  .login-card {
    padding: 24px 20px;
  }
}
```

- [ ] **Step 4: 启动开发服务器验证**

Run: `cd frontend/web && npm run dev`
Expected: 登录页输入框样式与修改前一致（颜色/背景/聚焦效果不变），卡片在小窗口下自适应宽度。`:deep()` 规则数量减少。

- [ ] **Step 5: 提交**

```bash
git add frontend/web/src/views/login/index.vue
git commit -m "feat(ui): 登录页优化 — CSS变量替换:deep()、响应式适配"
```

---

### Task 7: 最终验证 + 清理

- [ ] **Step 1: 完整构建验证**

Run: `cd frontend/web && npm run build`
Expected: 构建成功，无 TypeScript 错误，无 CSS 警告

- [ ] **Step 2: 浏览器完整验证清单**

在浏览器中逐一检查：
1. 登录页：卡片响应式、粒子动画正常、输入框样式正常
2. 侧边栏：渐变底色、Logo 渐变方块、激活指示条、底部用户信息
3. 侧边栏折叠：用户信息隐藏、Logo 仅显示方块+TN
4. 导航栏：毛玻璃效果、面包屑显示、通知/设置图标
5. 标签栏：半透明效果、标签 hover 平滑过渡、关闭按钮交互
6. 仪表盘：卡片圆角阴影、图标、趋势指示

- [ ] **Step 3: 提交最终状态（如有修复）**

```bash
git add -A
git commit -m "fix(ui): 视觉优化最终修复"
```
