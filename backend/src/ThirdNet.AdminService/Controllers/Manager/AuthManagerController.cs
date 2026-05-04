using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using ThirdNet.Admin.Common.Extensions;
using ThirdNet.AdminService.Auth;
using ThirdNet.AdminService.DTOs.Auth;
using ThirdNet.AdminService.Services;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Controllers.Manager
{
    /// <summary>
    /// 认证接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/manager/auth")]
    public class AuthManagerController : ControllerBase
    {
        private readonly AuthService _authService;

        /// <summary>
        /// 初始化认证控制器
        /// </summary>
        /// <param name="authService">认证服务</param>
        public AuthManagerController(AuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">登录请求</param>
        [NoAdminPermission]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var loginIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
            var result = await _authService.Login(request.user_name, request.password, loginIp);
            return Ok(result);
        }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        /// <param name="token">刷新令牌</param>
        [NoAdminPermission]
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var result = await _authService.RefreshToken(request.refresh_token);
            return Ok(result);
        }

        /// <summary>
        /// 获取当前用户信息
        /// </summary>
        [HttpGet("info")]
        public async Task<IActionResult> GetUserInfo()
        {
            var userId = User.GetUserId();
            var result = await _authService.GetUserInfo(userId);
            return Ok(result);
        }

        /// <summary>
        /// 登出
        /// </summary>
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            return Ok();
        }
    }
}
