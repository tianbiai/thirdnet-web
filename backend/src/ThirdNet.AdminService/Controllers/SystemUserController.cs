using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using ThirdNet.AdminService.Auth;
using ThirdNet.AdminService.DTOs.Auth;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.AdminService.Services;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Controllers
{
    /// <summary>
    /// 系统用户管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/system/user")]
    public class SystemUserController : ControllerBase
    {
        private readonly SysUserService _sysUserService;

        /// <summary>
        /// 初始化系统用户控制器
        /// </summary>
        /// <param name="sysUserService">系统用户服务</param>
        public SystemUserController(SysUserService sysUserService)
        {
            _sysUserService = sysUserService;
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="query">用户查询条件</param>
        [AdminPermission("sys:user:list")]
        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] UserQueryDto query)
        {
            var result = await _sysUserService.GetList(query, GetUserIdFromClaims(), User.FindFirst("user_name")?.Value ?? "");
            return Ok(result);
        }

        /// <summary>
        /// 根据ID获取用户信息
        /// </summary>
        /// <param name="id">用户ID</param>
        [AdminPermission("sys:user:query")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _sysUserService.GetById(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="dto">用户创建信息</param>
        [AdminPermission("sys:user:add")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] UserCreateDto dto)
        {
            var result = await _sysUserService.Add(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="dto">用户更新信息</param>
        [AdminPermission("sys:user:edit")]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UserUpdateDto dto)
        {
            var result = await _sysUserService.Update(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="id">用户ID</param>
        [AdminPermission("sys:user:remove")]
        [HttpPost("delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _sysUserService.Delete(id);
            return Ok();
        }

        /// <summary>
        /// 批量删除用户
        /// </summary>
        /// <param name="ids">用户ID列表</param>
        [AdminPermission("sys:user:remove")]
        [HttpPost("delete-batch")]
        public async Task<IActionResult> DeleteBatch([FromBody] List<long> ids)
        {
            await _sysUserService.DeleteBatch(ids);
            return Ok();
        }

        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="dto">重置密码信息</param>
        [AdminPermission("sys:user:resetPwd")]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            await _sysUserService.ResetPassword(dto);
            return Ok();
        }

        /// <summary>
        /// 更新当前用户个人资料
        /// </summary>
        /// <param name="dto">个人资料更新信息</param>
        [HttpPost("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userId = GetUserIdFromClaims();
            await _sysUserService.UpdateProfile(userId, dto);
            return Ok();
        }

        /// <summary>
        /// 上传用户头像
        /// </summary>
        [HttpPost("avatar")]
        public async Task<IActionResult> UploadAvatar()
        {
            var userId = GetUserIdFromClaims();
            var result = await _sysUserService.UpdateAvatar(userId);
            return Ok(result);
        }

        /// <summary>
        /// 修改当前用户密码
        /// </summary>
        /// <param name="dto">修改密码信息</param>
        [HttpPost("password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = GetUserIdFromClaims();
            await _sysUserService.ChangePassword(userId, dto);
            return Ok();
        }

        /// <summary>
        /// 分配用户角色
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="dto">角色分配信息</param>
        [AdminPermission("sys:user:edit")]
        [HttpPost("{id}/roles")]
        public async Task<IActionResult> AssignRoles(long id, [FromBody] AssignRolesDto dto)
        {
            await _sysUserService.AssignRoles(id, dto);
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
