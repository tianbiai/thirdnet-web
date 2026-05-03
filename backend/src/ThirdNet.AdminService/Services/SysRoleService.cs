using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThirdNet.Admin.Common.Enums;
using ThirdNet.Admin.Cache.Interfaces;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Services
{
    /// <summary>
    /// 系统角色服务：处理角色的增删改查、数据范围设置、菜单分配等业务逻辑
    /// </summary>
    public class SysRoleService
    {
        private readonly IDbContextFactory<AdminDbContext> _dbFactory;
        private readonly ICacheReader _cacheReader;
        private readonly ICacheRefresh _cacheRefresh;

        /// <summary>
        /// 初始化系统角色服务
        /// </summary>
        public SysRoleService(
            IDbContextFactory<AdminDbContext> dbFactory,
            ICacheReader cacheReader,
            ICacheRefresh cacheRefresh)
        {
            _dbFactory = dbFactory;
            _cacheReader = cacheReader;
            _cacheRefresh = cacheRefresh;
        }

        /// <summary>
        /// 获取角色分页列表
        /// </summary>
        public async Task<object> GetList(RoleQueryDto query)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 构建基础查询
            var queryable = db.SysRoles.AsNoTracking().AsQueryable();

            // 角色名称模糊查询
            if (!string.IsNullOrWhiteSpace(query.role_name))
            {
                queryable = queryable.Where(r => r.role_name.Contains(query.role_name));
            }

            // 角色标识模糊查询
            if (!string.IsNullOrWhiteSpace(query.role_key))
            {
                queryable = queryable.Where(r => r.role_key.Contains(query.role_key));
            }

            // 状态筛选
            if (query.status.HasValue)
            {
                queryable = queryable.Where(r => r.status == query.status.Value);
            }

            // 统计总数
            var total = await queryable.CountAsync();

            // 分页查询
            var list = await queryable
                .OrderBy(r => r.role_sort)
                .Skip((query.page_index - 1) * query.page_size)
                .Take(query.page_size)
                .ToListAsync();

            return new
            {
                total,
                list
            };
        }

        /// <summary>
        /// 根据ID获取角色详情，包含关联的菜单ID列表
        /// </summary>
        public async Task<object> GetById(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询角色信息
            var role = await db.SysRoles.AsNoTracking().FirstOrDefaultAsync(r => r.id == id);
            if (role == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "角色不存在");
            }

            // 查询关联的菜单ID列表
            var menuIds = await db.SysRoleMenus
                .AsNoTracking()
                .Where(rm => rm.role_id == id)
                .Select(rm => rm.menu_id)
                .ToListAsync();

            return new
            {
                role.id,
                role.role_name,
                role.role_key,
                role.role_sort,
                role.data_scope,
                role.status,
                role.remark,
                role.created_by,
                role.created_time,
                role.updated_by,
                role.updated_time,
                menu_ids = menuIds
            };
        }

        /// <summary>
        /// 新增角色
        /// </summary>
        public async Task<object> Add(RoleCreateDto dto, long createdBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 检查角色标识是否已存在
            var exists = await db.SysRoles.AnyAsync(r => r.role_key == dto.role_key);
            if (exists)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "角色标识已存在");
            }

            // 创建角色实体
            var role = new SysRole
            {
                role_name = dto.role_name,
                role_key = dto.role_key,
                role_sort = dto.role_sort,
                data_scope = dto.data_scope,
                status = dto.status,
                remark = dto.remark,
                created_by = createdBy,
                created_time = DateTime.Now
            };

            db.SysRoles.Add(role);
            await db.SaveChangesAsync();

            // 刷新角色缓存
            await _cacheRefresh.RefreshRoleDic();
            await _cacheRefresh.RefreshRole(role.id);

            return new { role.id };
        }

        /// <summary>
        /// 修改角色信息（不允许修改role_key）
        /// </summary>
        public async Task<object> Update(RoleUpdateDto dto, long updatedBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询角色
            var role = await db.SysRoles.FirstOrDefaultAsync(r => r.id == dto.id);
            if (role == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "角色不存在");
            }

            // 更新角色字段（不允许修改role_key）
            role.role_name = dto.role_name;
            role.role_sort = dto.role_sort;
            role.status = dto.status;
            role.remark = dto.remark;
            role.updated_by = updatedBy;
            role.updated_time = DateTime.Now;

            await db.SaveChangesAsync();

            // 刷新角色缓存
            await _cacheRefresh.RefreshRoleDic();
            await _cacheRefresh.RefreshRole(dto.id);

            return new { role.id };
        }

        /// <summary>
        /// 删除角色：删除前检查是否已分配给用户
        /// </summary>
        public async Task Delete(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询角色
            var role = await db.SysRoles.FirstOrDefaultAsync(r => r.id == id);
            if (role == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "角色不存在");
            }

            // 检查是否已分配给用户
            var hasUsers = await db.SysUserRoles.AnyAsync(ur => ur.role_id == id);
            if (hasUsers)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "该角色已分配给用户，无法删除");
            }

            // 删除角色菜单关联
            var roleMenus = await db.SysRoleMenus.Where(rm => rm.role_id == id).ToListAsync();
            db.SysRoleMenus.RemoveRange(roleMenus);

            // 删除角色部门关联（自定义数据范围）
            var roleDepts = await db.SysRoleDepts.Where(rd => rd.role_id == id).ToListAsync();
            db.SysRoleDepts.RemoveRange(roleDepts);

            // 删除角色
            db.SysRoles.Remove(role);
            await db.SaveChangesAsync();

            // 刷新缓存
            await _cacheRefresh.RefreshRoleDic();
            await _cacheRefresh.RefreshRoleMenu(id);
        }

        /// <summary>
        /// 更新角色数据范围：更新data_scope，Custom时保存SysRoleDept关联
        /// </summary>
        public async Task UpdateDataScope(DataScopeDto dto)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询角色
            var role = await db.SysRoles.FirstOrDefaultAsync(r => r.id == dto.role_id);
            if (role == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "角色不存在");
            }

            // 更新数据范围
            role.data_scope = dto.data_scope;
            role.updated_time = DateTime.Now;

            // 删除旧的部门关联
            var oldDepts = await db.SysRoleDepts.Where(rd => rd.role_id == dto.role_id).ToListAsync();
            db.SysRoleDepts.RemoveRange(oldDepts);

            // 如果数据范围为自定义，保存新的部门关联
            if (dto.data_scope == (int)DataScope.Custom && dto.dept_ids != null && dto.dept_ids.Any())
            {
                foreach (var deptId in dto.dept_ids)
                {
                    db.SysRoleDepts.Add(new SysRoleDept
                    {
                        role_id = dto.role_id,
                        dept_id = deptId
                    });
                }
            }

            await db.SaveChangesAsync();

            // 刷新角色缓存
            await _cacheRefresh.RefreshRoleDic();
            await _cacheRefresh.RefreshRole(dto.role_id);
        }

        /// <summary>
        /// 获取所有启用的角色下拉选项（id + role_name + role_key）
        /// </summary>
        public async Task<List<object>> GetOptionSelect()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询所有启用的角色
            var roles = await db.SysRoles
                .AsNoTracking()
                .Where(r => r.status == 0)
                .OrderBy(r => r.role_sort)
                .Select(r => new
                {
                    r.id,
                    r.role_name,
                    r.role_key
                })
                .ToListAsync();

            return roles.Cast<object>().ToList();
        }

        /// <summary>
        /// 分配角色菜单权限：删除旧关联，创建新关联，刷新受影响用户的权限缓存
        /// </summary>
        public async Task AssignMenus(long roleId, AssignMenusDto dto)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询角色是否存在
            var role = await db.SysRoles.FirstOrDefaultAsync(r => r.id == roleId);
            if (role == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "角色不存在");
            }

            // 删除旧的角色菜单关联
            var oldMenus = await db.SysRoleMenus.Where(rm => rm.role_id == roleId).ToListAsync();
            db.SysRoleMenus.RemoveRange(oldMenus);

            // 创建新的角色菜单关联
            if (dto.menu_ids != null && dto.menu_ids.Any())
            {
                foreach (var menuId in dto.menu_ids)
                {
                    db.SysRoleMenus.Add(new SysRoleMenu
                    {
                        role_id = roleId,
                        menu_id = menuId
                    });
                }
            }

            await db.SaveChangesAsync();

            // 刷新角色菜单缓存
            await _cacheRefresh.RefreshRoleMenu(roleId);

            // 找出所有拥有此角色的用户，逐个刷新权限缓存
            var userIds = await db.SysUserRoles
                .AsNoTracking()
                .Where(ur => ur.role_id == roleId)
                .Select(ur => ur.user_id)
                .Distinct()
                .ToListAsync();

            foreach (var userId in userIds)
            {
                await _cacheRefresh.RefreshUserPermissions(userId);
            }
        }
    }
}
