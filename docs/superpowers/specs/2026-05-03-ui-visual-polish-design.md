# UI 视觉精致化设计文档

**日期**: 2026-05-03
**范围**: 框架布局组件 + 仪表盘 + 登录页 + 设计令牌体系
**方向**: Apple 精致风，保持现有布局结构不变，提升视觉质量

---

## 1. 设计令牌体系

在 `src/styles/variables.css` 中追加 CSS 自定义属性，与已有的 `--el-color-primary` 和 `--el-border-radius-base` 并存。保留 Element Plus 变量覆写（`--el-*`）以兼容 Element Plus 组件内部使用；新增 `--color-*` / `--space-*` / `--shadow-*` / `--radius-*` 用于自定义组件。

### 1.1 色彩令牌

```css
:root {
  /* 品牌色 */
  --color-primary: #0071e3;
  --color-primary-light: rgba(0, 113, 227, 0.1);
  --color-primary-gradient: linear-gradient(135deg, #0071e3, #00a8ff);

  /* 表面色 */
  --color-bg-base: #ffffff;
  --color-bg-page: #f5f5f7;

  /* 侧边栏专用（非 dark mode token） */
  --color-sidebar-bg: linear-gradient(180deg, #1a1a2e, #16162a);
  --color-sidebar-text: rgba(255, 255, 255, 0.45);
  --color-sidebar-active-text: #ffffff;
  --color-sidebar-divider: rgba(255, 255, 255, 0.06);

  /* 文字色 */
  --color-text-primary: #1d1d1f;
  --color-text-secondary: #86868b;
  --color-text-muted: rgba(0, 0, 0, 0.25);

  /* 状态色 */
  --color-success: #34c759;
  --color-warning: #ff9500;
  --color-danger: #ff3b30;

  /* 边框/分隔 */
  --color-border: rgba(0, 0, 0, 0.06);
  --color-divider: rgba(0, 0, 0, 0.08);
}
```

**迁移说明**: 保留 `--el-color-primary: #0071e3` 覆写以兼容 Element Plus 组件。新代码使用 `--color-primary`。

### 1.2 间距令牌

```css
:root {
  --space-xs: 4px;   /* 标签间距、小图标间隙 */
  --space-sm: 8px;   /* 组件内间距、列表行间距 */
  --space-md: 16px;  /* 内容区内边距、卡片间距 */
  --space-lg: 24px;  /* 卡片内边距、区块间距 */
  --space-xl: 32px;  /* 页面标题下方、大区块间距 */
}
```

### 1.3 阴影令牌

```css
:root {
  --shadow-sm: 0 1px 3px rgba(0, 0, 0, 0.04);
  --shadow-md: 0 4px 12px rgba(0, 0, 0, 0.08);
  --shadow-lg: 0 8px 24px rgba(0, 0, 0, 0.12);
}
```

### 1.4 圆角令牌

```css
:root {
  --radius-sm: 4px;
  --radius-md: 8px;
  --radius-lg: 12px;
  --radius-full: 50%;
}
```

### 1.5 字体令牌

每个 token 拆分为独立属性，消费方式：`font-size: var(--font-title-size); font-weight: var(--font-title-weight);`

```css
:root {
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

### 1.6 浏览器兼容

所有使用 `backdrop-filter` 的地方必须同时添加 `-webkit-backdrop-filter` 前缀，与登录页现有模式保持一致。

---

## 2. 侧边栏优化

**文件**: `src/layouts/Sidebar.vue`

### 改动清单

| 属性 | Before | After |
|------|--------|-------|
| 底色 | `#1d1d1f` | `var(--color-sidebar-bg)` |
| Logo 图标 | 纯色 `#0071e3` 圆角 6px | 渐变 `var(--color-primary-gradient)` 圆角 8px |
| Logo 文字 | "ThirdNet Admin" | "ThirdNet"（更简洁） |
| 分隔线 | `rgba(255,255,255,0.08)` | `var(--color-sidebar-divider)` |
| 菜单默认文字色 | `#bfcbd9` | `var(--color-sidebar-text)` |
| 激活项 | 仅背景色高亮 | 保留半透明背景 + 左侧 2px 蓝色指示条 |
| hover 效果 | `!important` 覆盖 | 使用 CSS 变量 + transition，去掉 `!important` |
| 底部 | 无 | 新增用户信息区 |

### 激活项实现

CSS 选择器：`:deep(.el-menu-item.is-active)`
- 保留 `background: rgba(0, 113, 227, 0.2)` 半透明蓝色背景
- 新增 `border-left: 2px solid var(--color-primary)` 左侧指示条

### 折叠状态

当 `sidebarCollapsed = true`（宽度 64px）时：
- 底部用户信息区隐藏（仅展开时显示）
- Logo 文字隐藏，仅显示图标
- 菜单项仅显示图标

### 新增：底部用户信息区

**数据来源**: 从 `useAuthStore().currentUser` 读取：
- 名称：`nick_name || user_name`
- 角色：`roles[0]`（取第一个角色的名称），无角色时显示"普通用户"
- 头像：如果 `avatar` 字段非空则渲染为 `<img>`，否则显示首字母 + 渐变背景

```
+----------------------------------+
| [头像] Admin                     |
|        超级管理员                 |
+----------------------------------+
```

- 头像：28px 圆形，渐变背景 `linear-gradient(135deg, #667eea, #764ba2)`
- 名称：`rgba(255,255,255,0.85)` / 12px / font-weight 500
- 角色：`rgba(255,255,255,0.3)` / 10px
- 上方分隔线：`var(--color-sidebar-divider)`

---

## 3. 导航栏优化

**文件**: `src/layouts/Navbar.vue`

### 改动清单

| 属性 | Before | After |
|------|--------|-------|
| 背景 | `#ffffff` | `rgba(255,255,255,0.72)` + `backdrop-filter: blur(20px)` + `-webkit-backdrop-filter: blur(20px)` |
| 高度 | 48px | 不变 |
| 内边距 | 16px | 20px |
| 边框 | `1px solid #f0f0f0` | `1px solid var(--color-border)` |
| 左侧 | 仅汉堡图标 | 汉堡 + 竖分隔线 + 面包屑占位 |
| 右侧 | 用户名 + 圆形头像 | 通知图标 + 设置图标 + 竖分隔线 + 渐变头像 + 用户名 |
| 用户头像 | 纯色 `#0071e3` | 渐变 `linear-gradient(135deg, #667eea, #764ba2)` |

### 新增元素

- **面包屑区域**：汉堡菜单右侧，竖线分隔后显示当前路由的 meta.title。仅作视觉占位，从 `route.meta.title` 读取当前页面标题。如无标题则隐藏面包屑区域。
- **通知/设置图标**：使用 Element Plus 图标（Bell/Setting），颜色 `rgba(0,0,0,0.35)`。**仅作视觉占位，无点击行为。**

---

## 4. 标签栏优化

**文件**: `src/layouts/TagsView.vue`

### 改动清单

| 属性 | Before | After |
|------|--------|-------|
| 背景 | `#ffffff` | `rgba(255,255,255,0.5)` + `backdrop-filter: blur(10px)` + `-webkit-backdrop-filter: blur(10px)` |
| 边框 | `1px solid #f0f0f0` | `1px solid rgba(0,0,0,0.04)` |
| 非激活标签背景 | `#f5f5f7` | `rgba(0,0,0,0.04)` |
| 非激活标签文字 | `#606266` | `rgba(0,0,0,0.55)` |
| 激活标签 | 蓝底白字 | 不变，加 `font-weight: 500` |
| 关闭按钮 | 常显 | 降低不透明度 0.4，hover 时恢复 |
| 过渡动画 | 无 | `transition: all 0.2s ease` |
| 圆角 | 3px | `var(--radius-sm)` |

---

## 5. 仪表盘页面优化

**文件**: `src/views/dashboard/index.vue`

### 统计卡片改造

| 属性 | Before | After |
|------|--------|-------|
| 卡片圆角 | 8px | `var(--radius-lg)` |
| 卡片阴影 | 无 | `var(--shadow-sm)` |
| 卡片内边距 | 20px（仅底+左） | 20px 四周 |
| 标签文字 | `rgba(0,0,0,0.48)` 14px | `var(--color-text-muted)` 10px / uppercase / letter-spacing 0.04em / font-weight 600 |
| 数字 | 32px / font-weight 600 | `var(--font-display-size)` / `var(--font-display-weight)` / letter-spacing -0.03em |
| 图标 | 无 | 右上角 28px 圆角方块，每个卡片独立彩色背景 |
| 趋势指示 | 无 | 新增：绿色上涨 / 灰色持平（硬编码占位值） |

### 卡片布局结构

```
+------------------------------------+
| label (左上)           [icon] (右上) |
| 30px 数字 (左下)                    |
| 趋势指示 (数字下方)                  |
+------------------------------------+
```

flex 布局：`display: flex; justify-content: space-between; align-items: flex-start;`
- 左列（flex-direction: column）：标签 → 数字 → 趋势
- 右列：图标块

### 图标颜色分配

| 卡片 | 图标背景色 |
|------|-----------|
| 用户总数 | `rgba(0, 113, 227, 0.08)` (蓝) |
| 角色总数 | `rgba(255, 149, 0, 0.08)` (橙) |
| 菜单总数 | `rgba(52, 199, 89, 0.08)` (绿) |
| 部门总数 | `rgba(175, 82, 222, 0.08)` (紫) |

### 趋势指示器数据

趋势为硬编码占位值，不接入 API：
- 用户总数：`+12% 较上月`（绿色）
- 角色总数：`无变化`（灰色）
- 菜单总数：`+3 本周新增`（绿色）
- 部门总数：`无变化`（灰色）

---

## 6. 登录页优化

**文件**: `src/views/login/index.vue`

### 改动清单

| 属性 | Before | After |
|------|--------|-------|
| 卡片宽度 | 固定 420px | `max-width: 420px; width: min(420px, 90vw)` |
| `:deep()` 选择器 | 覆写 `.el-input__wrapper` 等内部类名 | 改用 Element Plus CSS 变量覆写 |
| 粒子动画 | 保持 | 不变 |
| 整体风格 | 保持暗色 | 不变 |

### 响应式适配

- 卡片宽度：`width: min(420px, 90vw)`
- 小屏幕（<480px）下卡片内边距从 `48px 40px 36px` 缩减为 `24px 20px`

### CSS 变量覆写方式

**作用域限定在登录页组件内**，避免影响管理区域的输入框。在登录页组件的 `<style>` 块中（非 `:root`）：

```css
/* 在登录页组件的 scoped style 或父容器选择器内 */
.login-container {
  --el-input-bg-color: rgba(255, 255, 255, 0.06);
  --el-input-border-color: rgba(255, 255, 255, 0.12);
  --el-input-text-color: rgba(255, 255, 255, 0.85);
  --el-input-placeholder-color: rgba(255, 255, 255, 0.3);
}
```

逐步替换 `:deep(.el-input__wrapper)` 等 fragile 选择器。对于 Element Plus 变量无法覆盖的样式（如 `.el-input__prefix`），保留 `:deep()` 但添加注释说明原因。

---

## 7. 不在范围内的事项

- TagsView 右键菜单功能实现（保持空操作）
- keep-alive 的 include/exclude 优化
- Dashboard 硬编码数据替换为 API 调用
- 深色模式切换功能
- 系统管理 CRUD 页面的视觉优化（仅框架层）
- 通知/设置图标的功能行为（仅占位）
