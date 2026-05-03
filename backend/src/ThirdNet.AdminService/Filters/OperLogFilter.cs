using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Filters
{
    /// <summary>
    /// 操作日志过滤器：自动记录标记了 [OperLog] 特性的接口操作
    /// </summary>
    public class OperLogFilter : IAsyncActionFilter
    {
        private readonly IDbContextFactory<AdminDbContext> _dbContextFactory;

        /// <summary>
        /// 初始化操作日志过滤器
        /// </summary>
        /// <param name="dbContextFactory">数据库上下文工厂</param>
        public OperLogFilter(IDbContextFactory<AdminDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        /// <summary>
        /// 在 Action 执行前后记录操作日志
        /// </summary>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
            var operLogAttr = actionDescriptor?.MethodInfo
                .GetCustomAttributes(typeof(OperLogAttribute), false)
                .FirstOrDefault() as OperLogAttribute;

            // 如果没有标记 [OperLog]，直接执行
            if (operLogAttr == null)
            {
                await next();
                return;
            }

            var httpContext = context.HttpContext;
            var startTime = DateTime.Now;

            // 执行 Action
            var resultContext = await next();

            // Action 执行后记录日志
            var userName = httpContext.User.FindFirst("user_name")?.Value;
            var userIdClaim = httpContext.User.FindFirst("user_id")?.Value;
            long? userId = null;
            if (!string.IsNullOrEmpty(userIdClaim) && long.TryParse(userIdClaim, out var uid))
            {
                userId = uid;
            }

            // 读取请求参数
            string requestParam = null;
            if (context.ActionArguments.Count > 0)
            {
                requestParam = System.Text.Json.JsonSerializer.Serialize(context.ActionArguments);
            }

            // 读取响应结果
            string responseResult = null;
            if (resultContext.Result != null)
            {
                responseResult = System.Text.Json.JsonSerializer.Serialize(resultContext.Result);
            }

            var operLog = new SysOperLog
            {
                title = operLogAttr.Title,
                business_type = operLogAttr.BusinessType,
                method = actionDescriptor?.ControllerTypeInfo.FullName + "." + actionDescriptor?.ActionName,
                request_url = httpContext.Request.Path,
                request_method = httpContext.Request.Method,
                request_param = requestParam,
                response_result = responseResult,
                user_id = userId,
                user_name = userName,
                oper_ip = httpContext.Connection.RemoteIpAddress?.ToString(),
                oper_time = startTime,
                cost_time = (long)(DateTime.Now - startTime).TotalMilliseconds,
                status = resultContext.Exception == null ? 0 : 1,
                error_msg = resultContext.Exception?.Message
            };

            await using var dbContext = await _dbContextFactory.CreateDbContextAsync();
            dbContext.SysOperLogs.Add(operLog);
            await dbContext.SaveChangesAsync();
        }
    }
}
