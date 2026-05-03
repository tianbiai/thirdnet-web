using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using ThirdNet.Admin.Cache.Interfaces;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Auth
{
    /// <summary>
    /// 管理后台权限过滤器：检查用户是否具备访问接口所需的权限
    /// </summary>
    public class AdminPermissionFilter : IAsyncActionFilter
    {
        private readonly ICacheReader _cacheReader;

        /// <summary>
        /// 初始化权限过滤器
        /// </summary>
        /// <param name="cacheReader">缓存读取器</param>
        public AdminPermissionFilter(ICacheReader cacheReader)
        {
            _cacheReader = cacheReader;
        }

        /// <summary>
        /// 在 Action 执行前进行权限校验
        /// </summary>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;

            // 1. 检查是否标记了 [NoAdminPermission]（action 或 controller 级别）
            var noPermissionAttr = actionDescriptor?.MethodInfo.GetCustomAttributes(typeof(NoAdminPermissionAttribute), true).FirstOrDefault()
                ?? actionDescriptor?.ControllerTypeInfo.GetCustomAttributes(typeof(NoAdminPermissionAttribute), true).FirstOrDefault();

            if (noPermissionAttr != null)
            {
                await next();
                return;
            }

            // 2. 从 Claims 获取用户名
            var userName = httpContext.User.FindFirst("user_name")?.Value;
            if (string.IsNullOrEmpty(userName))
            {
                throw new WebApiException(HttpStatusCode.Unauthorized, "未登录");
            }

            // 3. 超级管理员直接放行
            if (userName == "admin")
            {
                await next();
                return;
            }

            // 4. 从缓存检查用户状态
            var userIdClaim = httpContext.User.FindFirst("user_id")?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && long.TryParse(userIdClaim, out var userId))
            {
                var userInfo = await _cacheReader.GetUserInfo(userId);
                if (userInfo == null || userInfo.status != 0)
                {
                    throw new WebApiException(HttpStatusCode.Unauthorized, "用户已被禁用");
                }
            }

            // 5. 检查是否有 [AdminPermission] 特性
            var permissionAttrs = context.ActionDescriptor.EndpointMetadata
                .OfType<AdminPermissionAttribute>()
                .ToList();

            if (permissionAttrs.Count == 0)
            {
                // 无需额外权限，直接放行
                await next();
                return;
            }

            // 6. 从 Claims 获取用户权限列表
            var permissionsClaim = httpContext.User.FindFirst("permissions")?.Value;
            if (string.IsNullOrEmpty(permissionsClaim))
            {
                throw new WebApiException(HttpStatusCode.Forbidden, "无权限访问");
            }

            var userPermissions = permissionsClaim.Split(',');

            // 7. 检查是否包含所需权限
            foreach (var attr in permissionAttrs)
            {
                if (!userPermissions.Contains(attr.Permission))
                {
                    throw new WebApiException(HttpStatusCode.Forbidden, "无权限访问");
                }
            }

            await next();
        }
    }
}
