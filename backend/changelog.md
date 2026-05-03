# 变更日志 (Changelog)

> 记录 ThirdNet Admin 管理后台的版本演变和功能变更。

---

## 版本历史

### v0.1.0 (2026-05-03)

**类型**: 功能发布

**变更**:
- 初始化 ThirdNet.Admin 解决方案（4 个项目）
- Admin.Common：枚举（DataScope/MenuType/Status/BusinessType）、权限常量、接口（IDataScope）、SnakeCaseNamingPolicy
- AdminService.Database：10 个实体模型、AdminDbContext、Fluent API 配置、初始迁移
- Admin.Cache：5 个 View 模型、RedisHandler、CacheManager（RedisCacheManager 基类）
- AdminService：DTOs、Auth（AdminAccountValidator/AdminPermissionFilter）、Filters（OperLogFilter）、Startup/Program 完整配置
- Controllers：AuthController、SystemUserController、SystemRoleController、SystemMenuController、SystemDeptController、SystemDictTypeController、SystemDictDataController、SystemOperLogController、CommonController
- Services：对应各模块业务逻辑
- 种子数据：admin 账户、基础角色、系统菜单、系统字典

---

## API 变更记录

| API 端点 | 版本 | 变更类型 | 描述 |
|----------|------|----------|------|
| POST /api/auth/login | v0.1.0 | 新增 | 用户名密码登录 |
| POST /api/auth/refresh | v0.1.0 | 新增 | 刷新令牌 |
| GET /api/auth/info | v0.1.0 | 新增 | 获取当前用户信息 |
| POST /api/auth/logout | v0.1.0 | 新增 | 登出 |
| GET /api/system/user/list | v0.1.0 | 新增 | 分页查询用户 |
| GET /api/system/user/{id} | v0.1.0 | 新增 | 用户详情 |
| POST /api/system/user | v0.1.0 | 新增 | 新增用户 |
| POST /api/system/user/update | v0.1.0 | 新增 | 修改用户 |
| POST /api/system/user/delete/{id} | v0.1.0 | 新增 | 删除用户 |
| POST /api/system/user/delete-batch | v0.1.0 | 新增 | 批量删除用户 |
| POST /api/system/user/reset-password | v0.1.0 | 新增 | 重置密码 |
| POST /api/system/user/profile | v0.1.0 | 新增 | 修改个人信息 |
| POST /api/system/user/avatar | v0.1.0 | 新增 | 修改头像 |
| POST /api/system/user/password | v0.1.0 | 新增 | 修改密码 |
| POST /api/system/user/{id}/roles | v0.1.0 | 新增 | 分配用户角色 |
| GET /api/system/role/list | v0.1.0 | 新增 | 分页查询角色 |
| GET /api/system/role/{id} | v0.1.0 | 新增 | 角色详情 |
| POST /api/system/role | v0.1.0 | 新增 | 新增角色 |
| POST /api/system/role/update | v0.1.0 | 新增 | 修改角色 |
| POST /api/system/role/delete/{id} | v0.1.0 | 新增 | 删除角色 |
| POST /api/system/role/data-scope | v0.1.0 | 新增 | 修改数据权限范围 |
| GET /api/system/role/optionselect | v0.1.0 | 新增 | 角色下拉选项 |
| POST /api/system/role/{id}/menus | v0.1.0 | 新增 | 分配角色菜单权限 |
| GET /api/system/menu/list | v0.1.0 | 新增 | 查询菜单列表 |
| GET /api/system/menu/{id} | v0.1.0 | 新增 | 菜单详情 |
| POST /api/system/menu | v0.1.0 | 新增 | 新增菜单 |
| POST /api/system/menu/update | v0.1.0 | 新增 | 修改菜单 |
| POST /api/system/menu/delete/{id} | v0.1.0 | 新增 | 删除菜单 |
| GET /api/system/menu/tree | v0.1.0 | 新增 | 菜单树 |
| GET /api/system/dept/list | v0.1.0 | 新增 | 查询部门列表 |
| GET /api/system/dept/{id} | v0.1.0 | 新增 | 部门详情 |
| POST /api/system/dept | v0.1.0 | 新增 | 新增部门 |
| POST /api/system/dept/update | v0.1.0 | 新增 | 修改部门 |
| POST /api/system/dept/delete/{id} | v0.1.0 | 新增 | 删除部门 |
| GET /api/system/dept/tree | v0.1.0 | 新增 | 部门树 |
| GET /api/system/dict/type/list | v0.1.0 | 新增 | 分页查询字典类型 |
| GET /api/system/dict/type/{id} | v0.1.0 | 新增 | 字典类型详情 |
| POST /api/system/dict/type | v0.1.0 | 新增 | 新增字典类型 |
| POST /api/system/dict/type/update | v0.1.0 | 新增 | 修改字典类型 |
| POST /api/system/dict/type/delete/{id} | v0.1.0 | 新增 | 删除字典类型 |
| GET /api/system/dict/data/list | v0.1.0 | 新增 | 查询字典数据 |
| GET /api/system/dict/data/{id} | v0.1.0 | 新增 | 字典数据详情 |
| POST /api/system/dict/data | v0.1.0 | 新增 | 新增字典数据 |
| POST /api/system/dict/data/update | v0.1.0 | 新增 | 修改字典数据 |
| POST /api/system/dict/data/delete/{id} | v0.1.0 | 新增 | 删除字典数据 |
| GET /api/system/dict/data/type/{dict_type} | v0.1.0 | 新增 | 按类型获取字典数据 |
| GET /api/system/oper-log/list | v0.1.0 | 新增 | 分页查询操作日志 |
| POST /api/system/oper-log/delete/{ids} | v0.1.0 | 新增 | 批量删除日志 |
| POST /api/system/oper-log/clean | v0.1.0 | 新增 | 清空日志 |
| POST /api/common/upload | v0.1.0 | 新增 | 文件上传 |
| GET /api/common/download | v0.1.0 | 新增 | 文件下载 |

---

## 数据库变更记录

| 表名 | 版本 | 变更类型 | 描述 |
|------|------|----------|------|
| sys_user | v0.1.0 | 新增 | 用户表 |
| sys_role | v0.1.0 | 新增 | 角色表 |
| sys_menu | v0.1.0 | 新增 | 菜单表（树形） |
| sys_dept | v0.1.0 | 新增 | 部门表（树形） |
| sys_dict_type | v0.1.0 | 新增 | 字典类型表 |
| sys_dict_data | v0.1.0 | 新增 | 字典数据表 |
| sys_oper_log | v0.1.0 | 新增 | 操作日志表 |
| sys_user_role | v0.1.0 | 新增 | 用户-角色关联表 |
| sys_role_menu | v0.1.0 | 新增 | 角色-菜单关联表 |
| sys_role_dept | v0.1.0 | 新增 | 角色-部门关联表 |
