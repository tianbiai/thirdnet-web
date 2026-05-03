# ThirdNet Admin 管理后台 — 开发计划

> 创建日期：2026-05-03
> 技术栈：.NET 10 + EF Core (PostgreSQL) + Redis + ThirdNet.Core 框架

---

## 项目概述

构建 ThirdNet 管理后台 API 服务，提供用户、角色、权限、菜单、部门、字典、操作日志等通用 RBAC 功能。作为 ThirdNet 生态的基础设施，未来多个业务系统复用同一套用户权限体系。

## 服务规划

单服务架构，4 个项目：

| 项目 | 职责 |
|------|------|
| ThirdNet.Admin.Common | 通用帮助类（枚举、常量、接口） |
| ThirdNet.Admin.Cache | 缓存层（View + RedisHandler + CacheManager） |
| ThirdNet.AdminService.Database | 数据层（EF Core 实体 + DbContext + Fluent API） |
| ThirdNet.AdminService | WebApiService 主服务（Controller + Service + Auth） |

## 开发顺序

```
Task 1: 解决方案脚手架
  → Task 2: Admin.Common（枚举/常量/接口）
    → Task 3: Database（实体/DbContext/Fluent API/迁移）
      → Task 4: Cache（View/RedisHandler/CacheManager）
        → Task 5: DTOs
          → Task 6: 核心基础设施（Auth/Filters/Startup）
            ├→ Task 7: AuthController/AuthService
            └→ Task 8-13: 各模块 Controller/Service（可并行）
              → Task 14: 种子数据
                → Task 15: 端到端验证
```

## 技术架构

- .NET 10 WebApiService，引用 ThirdNet.Core (v10.0.2/v10.0.3) NuGet 包
- 独立 AdminDbContext，与 ThirdNetDbContext 共享数据库
- Redis 三层缓存（View + RedisHandler + CacheManager）
- JWT 认证 + AdminPermissionFilter 独立权限判定
- snake_case 命名规范（数据库字段 + JSON 序列化）
- API 仅使用 GET/POST 方法

## 设计文档

完整设计规格：`docs/superpowers/specs/2026-05-03-admin-platform-design.md`
实施计划详情：`docs/superpowers/plans/2026-05-03-admin-platform-plan.md`
