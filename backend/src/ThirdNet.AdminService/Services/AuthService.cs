using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThirdNet.Admin.Cache.Interfaces;
using ThirdNet.Admin.Cache.View;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Services
{
    /// <summary>
    /// 认证服务：处理登录、Token 刷新、获取用户信息
    /// </summary>
    public class AuthService
    {
        private readonly IDbContextFactory<AdminDbContext> _dbContextFactory;
        private readonly IAccountValidator _accountValidator;
        private readonly ICacheReader _cacheReader;
        private readonly JwtTokenManager _jwtTokenManager;

        /// <summary>
        /// 初始化认证服务
        /// </summary>
        public AuthService(
            IDbContextFactory<AdminDbContext> dbContextFactory,
            IAccountValidator accountValidator,
            ICacheReader cacheReader,
            JwtTokenManager jwtTokenManager)
        {
            _dbContextFactory = dbContextFactory;
            _accountValidator = accountValidator;
            _cacheReader = cacheReader;
            _jwtTokenManager = jwtTokenManager;
        }

        /// <summary>
        /// 用户登录：验证账号密码，创建 Access 和 Refresh Token
        /// </summary>
        public async Task<object> Login(string userName, string password, string loginIp)
        {
            var scopes = new[] { "offline_access" };
            var customClaims = await _accountValidator.Validate(userName, password, scopes);

            var accessToken = await _jwtTokenManager.CreateAccessToken(userName, "admin", customClaims);
            var refreshToken = await _jwtTokenManager.CreateRefreshToken(userName, "admin", customClaims);

            // 更新最后登录IP和时间
            await using var dbContext = await _dbContextFactory.CreateDbContextAsync();
            var user = await dbContext.SysUsers.FirstOrDefaultAsync(u => u.user_name == userName);
            if (user != null)
            {
                user.login_ip = loginIp;
                user.login_date = DateTime.Now;
                await dbContext.SaveChangesAsync();
            }

            return new
            {
                access_token = accessToken,
                refresh_token = refreshToken
            };
        }

        /// <summary>
        /// 获取当前用户信息：包含角色标识、权限标识和菜单树
        /// </summary>
        public async Task<object> GetUserInfo(long userId)
        {
            var userInfo = await _cacheReader.GetUserInfo(userId);
            if (userInfo == null)
            {
                throw new WebApiException(System.Net.HttpStatusCode.NotFound, "用户不存在");
            }

            await using var dbContext = await _dbContextFactory.CreateDbContextAsync();
            var roleIds = await dbContext.SysUserRoles
                .Where(ur => ur.user_id == userId)
                .Select(ur => ur.role_id)
                .ToListAsync();

            var roleDic = await _cacheReader.GetRoleDic();
            var roles = roleIds
                .Where(id => roleDic.TryGetValue(id, out var r) && r.status == 0)
                .Select(id => roleDic[id].role_key)
                .ToList();

            var permissions = await _cacheReader.GetUserPermissions(userId);
            var menus = await _cacheReader.GetMenuTree();

            return new
            {
                user_name = userInfo.user_name,
                nick_name = userInfo.nick_name,
                avatar = userInfo.avatar,
                dept_id = userInfo.dept_id,
                roles,
                permissions,
                menus
            };
        }

        /// <summary>
        /// 刷新令牌：验证旧的 refresh_token 并重新签发
        /// </summary>
        public async Task<object> RefreshToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new WebApiException(System.Net.HttpStatusCode.BadRequest, "刷新令牌不能为空");
            }

            var result = await _jwtTokenManager.CheckToken(token, "refresh_token", false);
            if (!result.IsValid)
            {
                throw new WebApiException(System.Net.HttpStatusCode.Unauthorized, "无效的刷新令牌");
            }

            if (!result.Claims.TryGetValue("name", out var nameObj) || nameObj == null)
            {
                throw new WebApiException(System.Net.HttpStatusCode.Unauthorized, "令牌信息不完整");
            }
            var userName = nameObj.ToString();

            long userId = 0;
            if (result.Claims.TryGetValue("user_id", out var userIdObj) && userIdObj != null)
            {
                long.TryParse(userIdObj.ToString(), out userId);
            }

            var userInfo = await _cacheReader.GetUserInfo(userId);
            if (userInfo == null || userInfo.status != 0)
            {
                throw new WebApiException(System.Net.HttpStatusCode.Unauthorized, "用户已被禁用或不存在");
            }

            var customClaims = new List<Claim>();
            if (result.ClaimsIdentity != null)
            {
                foreach (var claim in result.ClaimsIdentity.Claims)
                {
                    if (claim.Type != "name" && claim.Type != "token_type" && claim.Type != "jti")
                    {
                        customClaims.Add(claim);
                    }
                }
            }

            var accessToken = await _jwtTokenManager.CreateAccessToken(userName, "admin", customClaims);
            var refreshToken = await _jwtTokenManager.CreateRefreshToken(userName, "admin", customClaims);

            return new
            {
                access_token = accessToken,
                refresh_token = refreshToken
            };
        }
    }
}
