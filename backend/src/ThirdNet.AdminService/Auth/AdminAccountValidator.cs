using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;
using ThirdNet.Core.AspNetCore;
using ThirdNet.Core.Common;

namespace ThirdNet.AdminService.Auth
{
    /// <summary>
    /// 管理后台账号验证器：验证用户名密码并返回用户 Claims
    /// </summary>
    public class AdminAccountValidator : IAccountValidator
    {
        private readonly IDbContextFactory<AdminDbContext> _dbContextFactory;

        /// <summary>
        /// 初始化账号验证器
        /// </summary>
        /// <param name="dbContextFactory">数据库上下文工厂</param>
        public AdminAccountValidator(IDbContextFactory<AdminDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        /// <summary>
        /// 验证账号密码并返回 Claims 列表
        /// </summary>
        /// <param name="account">用户名</param>
        /// <param name="password">密码</param>
        /// <param name="scopes">权限范围</param>
        /// <returns>用户 Claims 列表</returns>
        public async Task<List<Claim>> Validate(string account, string password, string[] scopes)
        {
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            // 1. 查询用户
            var user = await dbContext.SysUsers
                .FirstOrDefaultAsync(u => u.user_name == account && u.status == 0);

            if (user == null)
            {
                throw new WebApiException(HttpStatusCode.Unauthorized, "用户名或密码错误");
            }

            // 2. 验证密码
            var hashedPassword = password.ToHexPbkdf2Password(user.salt);
            if (user.password_hash != hashedPassword)
            {
                throw new WebApiException(HttpStatusCode.Unauthorized, "用户名或密码错误");
            }

            // 3. 查询用户角色
            var roleIds = await dbContext.SysUserRoles
                .Where(ur => ur.user_id == user.id)
                .Select(ur => ur.role_id)
                .ToListAsync();

            var roleKeys = await dbContext.SysRoles
                .Where(r => roleIds.Contains(r.id) && r.status == 0)
                .Select(r => r.role_key)
                .ToListAsync();

            // 4. 查询用户权限
            var menuIds = await dbContext.SysRoleMenus
                .Where(rm => roleIds.Contains(rm.role_id))
                .Select(rm => rm.menu_id)
                .ToListAsync();

            var permissions = await dbContext.SysMenus
                .Where(m => menuIds.Contains(m.id) && m.status == 0
                    && !string.IsNullOrEmpty(m.permission))
                .Select(m => m.permission)
                .Distinct()
                .ToListAsync();

            // 5. 构造 Claims
            var claims = new List<Claim>
            {
                new Claim("user_id", user.id.ToString()),
                new Claim("user_name", user.user_name),
                new Claim("dept_id", user.dept_id.ToString()),
                new Claim("roles", string.Join(",", roleKeys)),
                new Claim("permissions", string.Join(",", permissions))
            };

            return claims;
        }
    }
}
