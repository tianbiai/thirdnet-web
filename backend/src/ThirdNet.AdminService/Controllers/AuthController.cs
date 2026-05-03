using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using ThirdNet.AdminService.Auth;
using ThirdNet.AdminService.DTOs.Auth;
using ThirdNet.AdminService.Services;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Controllers
{
    /// <summary>
    /// 认证接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        /// <summary>
        /// 初始化认证控制器
        /// </summary>
        /// <param name="authService">认证服务</param>
        public AuthController(AuthService authService)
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
            var result = await _authService.Login(request.user_name, request.password);
            return Ok(result);
        }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        /// <param name="token">刷新令牌</param>
        [NoAdminPermission]
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] string token)
        {
            var result = await _authService.RefreshToken(token);
            return Ok(result);
        }

        /// <summary>
        /// 获取当前用户信息
        /// </summary>
        [HttpGet("info")]
        public async Task<IActionResult> GetUserInfo()
        {
            var userId = GetUserIdFromClaims();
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

        /// <summary>
        /// 从Claims中获取用户ID
        /// </summary>
        private long GetUserIdFromClaims()
        {
            var claim = User.FindFirst("user_id");
            if (claim == null) throw new WebApiException(System.Net.HttpStatusCode.Unauthorized, "未登录");
            return long.Parse(claim.Value);
        }
    }
}
