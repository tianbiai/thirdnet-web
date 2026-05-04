using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThirdNet.Admin.Common.Enums;
using ThirdNet.Admin.Cache.Interfaces;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.Core.AspNetCore;
using ThirdNet.Core.Common;

namespace ThirdNet.AdminService.Services
{
    /// <summary>
    /// 系统用户服务：处理用户的增删改查、密码管理、角色分配等业务逻辑
    /// </summary>
    public class SysUserService
    {
        private readonly IDbContextFactory<AdminDbContext> _dbFactory;
        private readonly ICacheReader _cacheReader;
        private readonly ICacheRefresh _cacheRefresh;

        /// <summary>
        /// 初始化系统用户服务
        /// </summary>
        public SysUserService(
            IDbContextFactory<AdminDbContext> dbFactory,
            ICacheReader cacheReader,
            ICacheRefresh cacheRefresh)
        {
            _dbFactory = dbFactory;
            _cacheReader = cacheReader;
            _cacheRefresh = cacheRefresh;
        }

        /// <summary>
        /// 获取用户分页列表，支持部门筛选和数据范围过滤
        /// </summary>
        public async Task<object> GetList(UserQueryDto query, long currentUserId, string currentUserName)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 构建基础查询
            var queryable = db.SysUsers.AsNoTracking().AsQueryable();

            // 用户名模糊查询
            if (!string.IsNullOrWhiteSpace(query.user_name))
            {
                queryable = queryable.Where(u => u.user_name.Contains(query.user_name));
            }

            // 状态筛选
            if (query.status.HasValue)
            {
                queryable = queryable.Where(u => u.status == query.status.Value);
            }

            // 部门筛选（包含子部门）
            if (query.dept_id.HasValue && query.dept_id.Value > 0)
            {
                var deptIds = await GetDeptAndChildrenIds(query.dept_id.Value);
                queryable = queryable.Where(u => deptIds.Contains(u.dept_id));
            }

            // 非管理员用户应用数据范围过滤
            if (currentUserName != "admin")
            {
                queryable = await ApplyDataScopeFilter(queryable, currentUserId, db);
            }

            // 统计总数
            var total = await queryable.CountAsync();

            // 分页查询
            var list = await queryable
                .OrderByDescending(u => u.created_time)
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
        /// 根据ID获取用户详情，包含关联的角色ID列表
        /// </summary>
        public async Task<object> GetById(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询用户信息
            var user = await db.SysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.id == id);
            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "用户不存在");
            }

            // 查询关联的角色ID列表
            var roleIds = await db.SysUserRoles
                .AsNoTracking()
                .Where(ur => ur.user_id == id)
                .Select(ur => ur.role_id)
                .ToListAsync();

            return new
            {
                user.id,
                user.user_name,
                user.nick_name,
                user.email,
                user.phone,
                user.avatar,
                user.dept_id,
                user.status,
                user.remark,
                user.created_by,
                user.created_time,
                user.updated_by,
                user.updated_time,
                role_ids = roleIds
            };
        }

        /// <summary>
        /// 新增用户：检查用户名唯一性，生成密码盐值和哈希，创建用户角色关联
        /// </summary>
        public async Task<object> Add(UserCreateDto dto, long createdBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 检查用户名是否已存在
            var exists = await db.SysUsers.AnyAsync(u => u.user_name == dto.user_name);
            if (exists)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "用户名已存在");
            }

            // 生成16位盐值
            var salt = Guid.NewGuid().ToString("N")[..16];

            // 创建用户实体
            var user = new SysUser
            {
                user_name = dto.user_name,
                password_hash = dto.password.ToHexPbkdf2Password(salt),
                salt = salt,
                nick_name = dto.nick_name,
                email = dto.email,
                phone = dto.phone,
                dept_id = dto.dept_id,
                status = dto.status,
                remark = dto.remark,
                created_by = createdBy,
                created_time = DateTime.Now
            };

            db.SysUsers.Add(user);
            await db.SaveChangesAsync();

            // 如果有角色ID列表，创建用户角色关联
            if (dto.role_ids != null && dto.role_ids.Any())
            {
                foreach (var roleId in dto.role_ids)
                {
                    db.SysUserRoles.Add(new SysUserRole
                    {
                        user_id = user.id,
                        role_id = roleId
                    });
                }
                await db.SaveChangesAsync();
            }

            // 刷新用户相关缓存
            await _cacheRefresh.RefreshUserDic();
            await _cacheRefresh.RefreshUser(user.id);

            // 如果有角色，刷新用户权限缓存
            if (dto.role_ids != null && dto.role_ids.Any())
            {
                await _cacheRefresh.RefreshUserPermissions(user.id);
            }

            return new { user.id };
        }

        /// <summary>
        /// 修改用户信息：更新用户字段并替换角色关联
        /// </summary>
        public async Task<object> Update(UserUpdateDto dto, long updatedBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询用户
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.id == dto.id);
            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "用户不存在");
            }

            // 更新用户字段
            user.nick_name = dto.nick_name;
            user.email = dto.email;
            user.phone = dto.phone;
            user.dept_id = dto.dept_id;
            user.status = dto.status;
            user.remark = dto.remark;
            user.updated_by = updatedBy;
            user.updated_time = DateTime.Now;

            // 删除旧的角色关联
            var oldRoles = await db.SysUserRoles.Where(ur => ur.user_id == dto.id).ToListAsync();
            db.SysUserRoles.RemoveRange(oldRoles);

            // 创建新的角色关联
            if (dto.role_ids != null && dto.role_ids.Any())
            {
                foreach (var roleId in dto.role_ids)
                {
                    db.SysUserRoles.Add(new SysUserRole
                    {
                        user_id = dto.id,
                        role_id = roleId
                    });
                }
            }

            await db.SaveChangesAsync();

            // 刷新用户相关缓存
            await _cacheRefresh.RefreshUserDic();
            await _cacheRefresh.RefreshUser(dto.id);
            await _cacheRefresh.RefreshUserPermissions(dto.id);

            return new { user.id };
        }

        /// <summary>
        /// 删除用户：先删除角色关联，再删除用户
        /// </summary>
        public async Task Delete(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询用户
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.id == id);
            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "用户不存在");
            }

            // 删除用户角色关联
            var userRoles = await db.SysUserRoles.Where(ur => ur.user_id == id).ToListAsync();
            db.SysUserRoles.RemoveRange(userRoles);

            // 删除用户
            db.SysUsers.Remove(user);
            await db.SaveChangesAsync();

            // 刷新缓存
            await _cacheRefresh.RefreshUserDic();
            await _cacheRefresh.RemovePermissionCache(id);
        }

        /// <summary>
        /// 批量删除用户
        /// </summary>
        public async Task DeleteBatch(List<long> ids)
        {
            if (ids == null || !ids.Any()) return;

            await using var db = await _dbFactory.CreateDbContextAsync();

            // 删除用户角色关联
            var userRoles = await db.SysUserRoles.Where(ur => ids.Contains(ur.user_id)).ToListAsync();
            db.SysUserRoles.RemoveRange(userRoles);

            // 删除用户
            var users = await db.SysUsers.Where(u => ids.Contains(u.id)).ToListAsync();
            db.SysUsers.RemoveRange(users);

            await db.SaveChangesAsync();

            // 刷新缓存
            await _cacheRefresh.RefreshUserDic();
            await Task.WhenAll(ids.Select(id => _cacheRefresh.RemovePermissionCache(id)));
        }

        /// <summary>
        /// 重置用户密码：生成新盐值并设置新密码
        /// </summary>
        public async Task ResetPassword(ResetPasswordDto dto)
        {
            ValidatePasswordComplexity(dto.new_password);

            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询用户
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.id == dto.user_id);
            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "用户不存在");
            }

            // 生成新盐值和新密码
            var salt = Guid.NewGuid().ToString("N")[..16];
            user.salt = salt;
            user.password_hash = dto.new_password.ToHexPbkdf2Password(salt);
            user.updated_time = DateTime.Now;

            await db.SaveChangesAsync();
        }

        /// <summary>
        /// 更新当前用户的个人资料
        /// </summary>
        public async Task UpdateProfile(long userId, UpdateProfileDto dto)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询用户
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.id == userId);
            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "用户不存在");
            }

            // 更新个人资料字段
            user.nick_name = dto.nick_name;
            user.email = dto.email;
            user.phone = dto.phone;
            user.updated_time = DateTime.Now;

            await db.SaveChangesAsync();

            // 刷新用户缓存
            await _cacheRefresh.RefreshUser(userId);
        }

        /// <summary>
        /// 上传用户头像（简单实现，返回空字符串）
        /// </summary>
        public async Task<string> UpdateAvatar(long userId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询用户
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.id == userId);
            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "用户不存在");
            }

            // 简单实现：返回空字符串，实际项目中应处理文件上传
            var avatarPath = string.Empty;
            user.avatar = avatarPath;
            user.updated_time = DateTime.Now;

            await db.SaveChangesAsync();
            await _cacheRefresh.RefreshUser(userId);

            return avatarPath;
        }

        /// <summary>
        /// 修改当前用户密码：验证旧密码后设置新密码
        /// </summary>
        public async Task ChangePassword(long userId, ChangePasswordDto dto)
        {
            ValidatePasswordComplexity(dto.new_password);

            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询用户
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.id == userId);
            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "用户不存在");
            }

            // 验证旧密码
            var oldHash = dto.old_password.ToHexPbkdf2Password(user.salt);
            if (oldHash != user.password_hash)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "旧密码不正确");
            }

            // 生成新盐值和新密码
            var salt = Guid.NewGuid().ToString("N")[..16];
            user.salt = salt;
            user.password_hash = dto.new_password.ToHexPbkdf2Password(salt);
            user.updated_time = DateTime.Now;

            await db.SaveChangesAsync();
        }

        /// <summary>
        /// 分配用户角色：删除旧关联，创建新关联，刷新权限缓存
        /// </summary>
        public async Task AssignRoles(long userId, AssignRolesDto dto)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询用户是否存在
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.id == userId);
            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "用户不存在");
            }

            // 删除旧的角色关联
            var oldRoles = await db.SysUserRoles.Where(ur => ur.user_id == userId).ToListAsync();
            db.SysUserRoles.RemoveRange(oldRoles);

            // 校验角色ID是否存在
            if (dto.role_ids != null && dto.role_ids.Any())
            {
                var existingRoleIds = await db.SysRoles
                    .Where(r => dto.role_ids.Contains(r.id))
                    .Select(r => r.id)
                    .ToListAsync();

                var invalidIds = dto.role_ids.Except(existingRoleIds).ToList();
                if (invalidIds.Any())
                {
                    throw new WebApiException(HttpStatusCode.BadRequest, $"角色ID不存在: {string.Join(",", invalidIds)}");
                }
            }

            // 创建新的角色关联
            {
                foreach (var roleId in dto.role_ids)
                {
                    db.SysUserRoles.Add(new SysUserRole
                    {
                        user_id = userId,
                        role_id = roleId
                    });
                }
            }

            await db.SaveChangesAsync();

            // 刷新用户权限缓存
            await _cacheRefresh.RefreshUserPermissions(userId);
        }

        /// <summary>
        /// 获取指定部门及其所有子部门的ID列表
        /// </summary>
        private async Task<List<long>> GetDeptAndChildrenIds(long deptId)
        {
            // 从缓存获取部门子节点
            var children = await _cacheReader.GetDeptChildren(deptId);
            var result = new List<long> { deptId };
            result.AddRange(children);
            return result;
        }

        /// <summary>
        /// 应用数据范围过滤：根据当前用户的角色数据范围限制查询结果
        /// </summary>
        private async Task<IQueryable<SysUser>> ApplyDataScopeFilter(IQueryable<SysUser> queryable, long currentUserId, AdminDbContext db)
        {

            // 获取当前用户的角色ID列表
            var roleIds = await db.SysUserRoles
                .AsNoTracking()
                .Where(ur => ur.user_id == currentUserId)
                .Select(ur => ur.role_id)
                .ToListAsync();

            if (!roleIds.Any())
            {
                // 无角色用户只能查看自己
                return queryable.Where(u => u.id == currentUserId);
            }

            // 获取所有角色的数据范围，取最宽松的权限（数值最小的）
            var roles = await db.SysRoles
                .AsNoTracking()
                .Where(r => roleIds.Contains(r.id))
                .ToListAsync();

            var minDataScope = roles.Min(r => r.data_scope);

            // 根据数据范围应用过滤
            switch ((DataScope)minDataScope)
            {
                case DataScope.All:
                    // 全部数据，不过滤
                    return queryable;

                case DataScope.Department:
                    // 本部门：获取当前用户部门ID
                    var currentUser = await db.SysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.id == currentUserId);
                    if (currentUser != null)
                    {
                        return queryable.Where(u => u.dept_id == currentUser.dept_id);
                    }
                    return queryable;

                case DataScope.DepartmentAndBelow:
                    // 本部门及以下：获取当前用户部门及其子部门
                    var userDept = await db.SysUsers.AsNoTracking().FirstOrDefaultAsync(u => u.id == currentUserId);
                    if (userDept != null)
                    {
                        var deptIds = await GetDeptAndChildrenIds(userDept.dept_id);
                        return queryable.Where(u => deptIds.Contains(u.dept_id));
                    }
                    return queryable;

                case DataScope.Self:
                    // 仅本人
                    return queryable.Where(u => u.id == currentUserId);

                case DataScope.Custom:
                    // 自定义：从SysRoleDept获取允许的部门ID列表
                    var allowedDeptIds = await db.SysRoleDepts
                        .AsNoTracking()
                        .Where(rd => roleIds.Contains(rd.role_id))
                        .Select(rd => rd.dept_id)
                        .Distinct()
                        .ToListAsync();

                    if (allowedDeptIds.Any())
                    {
                        return queryable.Where(u => allowedDeptIds.Contains(u.dept_id));
                    }
                    // 如果没有自定义部门，只能看自己
                    return queryable.Where(u => u.id == currentUserId);

                default:
                    return queryable.Where(u => u.id == currentUserId);
            }
        }

        /// <summary>
        /// 校验密码复杂度：不少于6位，且须包含数字、字母和符号
        /// </summary>
        private static void ValidatePasswordComplexity(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "密码不少于6位，且须包含数字、字母和符号");
            }

            var hasLetter = Regex.IsMatch(password, @"[a-zA-Z]");
            var hasDigit = Regex.IsMatch(password, @"\d");
            var hasSymbol = Regex.IsMatch(password, @"[^a-zA-Z0-9]");

            if (!hasLetter || !hasDigit || !hasSymbol)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "密码不少于6位，且须包含数字、字母和符号");
            }
        }
    }
}
