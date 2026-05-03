# ThirdNet AdminService — 服务规格说明书

> 完整设计规格参见：`docs/superpowers/specs/2026-05-03-admin-platform-design.md`

---

## 业务与功能

### 服务概述

**服务名称**：AdminService

**服务职责**：
- 提供管理后台 RBAC 权限管理（用户/角色/菜单/部门/字典）
- 独立的权限判定体系（AdminPermissionFilter）
- 操作日志自动记录
- JWT 认证（AdminAccountValidator）

### 功能模块

| 优先级 | 模块 | 描述 |
|--------|------|------|
| P0 | 认证 | 登录/登出/令牌刷新/用户信息 |
| P0 | 用户管理 | CRUD + 重置密码 + 分配角色 |
| P0 | 角色管理 | CRUD + 分配菜单权限 + 数据范围 |
| P0 | 菜单管理 | CRUD（目录/菜单/按钮三级） |
| P0 | 部门管理 | CRUD（树形结构） |
| P0 | 字典管理 | 字典类型 + 字典数据 CRUD |
| P1 | 操作日志 | 只读查询 + 批量删除 + 清空 |
| P1 | 公共接口 | 文件上传/下载 |

### API 接口清单

参见 changelog.md 中的 API 变更记录，共 33 个端点。

---

## 数据模型

10 个实体：SysUser、SysRole、SysMenu、SysDept、SysDictType、SysDictData、SysOperLog、SysUserRole、SysRoleMenu、SysRoleDept

所有字段使用 snake_case 命名，Fluent API 配置，字符串字段使用 PostgreSQL text 类型。

---

## 架构设计

### 项目结构

```
ThirdNet.Admin.sln
├── src/
│   ├── ThirdNet.Admin.Common/           类库
│   ├── ThirdNet.Admin.Cache/            类库
│   ├── ThirdNet.AdminService.Database/  类库
│   └── ThirdNet.AdminService/           WebApiService
└── tests/
    └── ThirdNet.AdminService.Test/
```

### 分层架构

- **Common 层**：枚举、常量、接口、扩展方法
- **Database 层**：实体模型、Fluent API 配置、AdminDbContext
- **Cache 层**：View 模型、RedisHandler（SQL 查询）、CacheManager（RedisCacheManager）
- **Service 层**：业务逻辑（Controller → Service → CacheManager/DbContext）
- **Auth 层**：AdminAccountValidator、AdminPermissionFilter、OperLogFilter

---

## 安全与认证

- JWT 认证（RSA 签名），AdminAccountValidator 实现 IAccountValidator
- AdminPermissionFilter 独立权限判定（绕过 ThirdNetAuthorizationHandler）
- 密码 PBKDF2 + Salt 哈希
- admin 超级管理员绕过所有权限检查

---

## 性能优化

### 缓存策略

Redis 三层架构（View + RedisHandler + CacheManager），业务数据 8h TTL，参考数据 24h TTL。

### 数据库优化

- 原生 SQL 查询（RedisHandler）
- AsNoTracking 读取
- 分页查询
