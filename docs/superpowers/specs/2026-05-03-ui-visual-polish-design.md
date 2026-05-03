# UI 视觉精致化设计文档

**日期**: 2026-05-03
**范围**: 框架布局组件 + 仪表盘 + 登录页 + 设计令牌体系
**方向**: Apple 精致风，保持现有布局结构不变，提升视觉质量

---

## 1. 设计令牌体系

在 `src/styles/variables.css` 中建立统一的 CSS 自定义属性系统，替代散落在各组件中的硬编码值。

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
  --color-dark-surface: #1d1d1f;
  --color-dark-surface-alt: #1a1a2e;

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

```css
:root {
  --font-display: 700 30px/1.2 var(--el-font-family);
  --font-title: 700 17px/1.3 var(--el-font-family);
  --font-body: 400 14px/1.5 var(--el-font-family);
  --font-caption: 400 12px/1.4 var(--el-font-family);
}
```

---

## 2. 侧边栏优化

**文件**: `src/layouts/Sidebar.vue`

### 改动清单

| 属性 | Before | After |
|------|--------|-------|
| 底色 | `#1d1d1f` | `linear-gradient(180deg, #1a1a2e, #16162a)` |
| Logo 图标 | 纯色 `#0071e3` 圆角 6px | 渐变 `#0071e3 → #00a8ff` 圆角 8px |
| Logo 文字 | "ThirdNet Admin" | "ThirdNet"（更简洁） |
| 分隔线 | `rgba(255,255,255,0.08)` | `rgba(255,255,255,0.06)` |
| 菜单默认文字色 | `#bfcbd9` | `rgba(255,255,255,0.45)` |
| 激活项 | 仅背景色高亮 | 加左侧 2px 蓝色指示条 `border-left` |
| hover 效果 | `!important` 覆盖 | 使用 CSS 变量 + transition，去掉 `!important` |
| 底部 | 无 | 新增用户信息区（头像 + 名称 + 角色） |

### 新增：底部用户信息区

```
+----------------------------------+
| [头像圆形] Admin                 |
|            超级管理员             |
+----------------------------------+
```

- 头像：28px 圆形，渐变背景 `linear-gradient(135deg, #667eea, #764ba2)`
- 名称：`rgba(255,255,255,0.85)` / 12px / font-weight 500
- 角色：`rgba(255,255,255,0.3)` / 10px
- 上方分隔线：`rgba(255,255,255,0.06)`

---

## 3. 导航栏优化

**文件**: `src/layouts/Navbar.vue`

### 改动清单

| 属性 | Before | After |
|------|--------|-------|
| 背景 | `#ffffff` | `rgba(255,255,255,0.72)` + `backdrop-filter: blur(20px)` |
| 高度 | 48px | 不变 |
| 内边距 | 16px | 20px |
| 边框 | `1px solid #f0f0f0` | `1px solid rgba(0,0,0,0.06)` |
| 左侧 | 仅汉堡图标 | 汉堡 + 竖分隔线 + 面包屑占位 |
| 右侧 | 用户名 + 圆形头像 | 通知图标 + 设置图标 + 竖分隔线 + 渐变头像 + 用户名 |
| 用户头像 | 纯色 `#0071e3` | 渐变 `linear-gradient(135deg, #667eea, #764ba2)` |

### 新增元素

- **面包屑区域**：汉堡菜单右侧，竖线分隔后显示当前页面路径（灰色小字）
- **通知/设置图标**：使用 Element Plus 图标（Bell/Setting），颜色 `rgba(0,0,0,0.35)`

---

## 4. 标签栏优化

**文件**: `src/layouts/TagsView.vue`

### 改动清单

| 属性 | Before | After |
|------|--------|-------|
| 背景 | `#ffffff` | `rgba(255,255,255,0.5)` + `backdrop-filter: blur(10px)` |
| 边框 | `1px solid #f0f0f0` | `1px solid rgba(0,0,0,0.04)` |
| 非激活标签背景 | `#f5f5f7` | `rgba(0,0,0,0.04)` |
| 非激活标签文字 | `#606266` | `rgba(0,0,0,0.55)` |
| 激活标签 | 蓝底白字 | 不变，加 `font-weight: 500` |
| 关闭按钮 | 常显 | 降低不透明度 0.4，hover 时恢复 |
| 过渡动画 | 无 | `transition: all 0.2s ease` |
| 圆角 | 3px | 4px |

---

## 5. 仪表盘页面优化

**文件**: `src/views/dashboard/index.vue`

### 统计卡片改造

| 属性 | Before | After |
|------|--------|-------|
| 卡片圆角 | 8px | 12px |
| 卡片阴影 | 无 | `var(--shadow-sm)` |
| 卡片内边距 | 20px（仅底+左） | 20px 四周 |
| 标签文字 | `rgba(0,0,0,0.48)` 14px | `var(--color-text-muted)` 10px / uppercase / letter-spacing 0.04em / font-weight 600 |
| 数字 | 32px / font-weight 600 | 30px / font-weight 700 / letter-spacing -0.03em |
| 图标 | 无 | 右上角 28px 圆角方块，每个卡片独立彩色背景 |
| 趋势指示 | 无 | 新增：绿色上涨 / 灰色持平 |

### 图标颜色分配

| 卡片 | 图标背景色 |
|------|-----------|
| 用户总数 | `rgba(0, 113, 227, 0.08)` (蓝) |
| 角色总数 | `rgba(255, 149, 0, 0.08)` (橙) |
| 菜单总数 | `rgba(52, 199, 89, 0.08)` (绿) |
| 部门总数 | `rgba(175, 82, 222, 0.08)` (紫) |

---

## 6. 登录页优化

**文件**: `src/views/login/index.vue`

### 改动清单

| 属性 | Before | After |
|------|--------|-------|
| 卡片宽度 | 固定 420px | `max-width: 420px; width: 90vw` |
| `:deep()` 选择器 | 覆写 `.el-input__wrapper` 等内部类名 | 改用 Element Plus CSS 变量（`--el-input-bg-color` 等）覆写 |
| 粒子动画 | 保持 | 不变 |
| 整体风格 | 保持暗色 | 不变 |

### 响应式适配

- 卡片宽度：`width: min(420px, 90vw)`
- 小屏幕下内边距自适应缩减

### CSS 变量覆写方式

```css
/* 替代 :deep(.el-input__wrapper) 等 */
:root {
  --el-input-bg-color: rgba(255, 255, 255, 0.06);
  --el-input-border-color: rgba(255, 255, 255, 0.12);
  --el-input-text-color: rgba(255, 255, 255, 0.85);
}
```

---

## 7. 不在范围内的事项

- TagsView 右键菜单功能实现（保持空操作）
- keep-alive 的 include/exclude 优化
- Dashboard 硬编码数据替换为 API 调用
- 深色模式切换功能
- 系统管理 CRUD 页面的视觉优化（仅框架层）
