using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;
using ThirdNet.AdminService.Auth;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.AdminService.Services;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Controllers
{
    /// <summary>
    /// 系统部门管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/system/dept")]
    public class SystemDeptController : ControllerBase
    {
        private readonly SysDeptService _sysDeptService;

        /// <summary>
        /// 初始化系统部门控制器
        /// </summary>
        /// <param name="sysDeptService">系统部门服务</param>
        public SystemDeptController(SysDeptService sysDeptService)
        {
            _sysDeptService = sysDeptService;
        }

        /// <summary>
        /// 获取部门列表
        /// </summary>
        [AdminPermission("sys:dept:list")]
        [HttpGet("list")]
        public async Task<IActionResult> GetList()
        {
            var result = await _sysDeptService.GetList();
            return Ok(result);
        }

        /// <summary>
        /// 根据ID获取部门信息
        /// </summary>
        /// <param name="id">部门ID</param>
        [AdminPermission("sys:dept:query")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _sysDeptService.GetById(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增部门
        /// </summary>
        /// <param name="dto">部门创建信息</param>
        [AdminPermission("sys:dept:add")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] DeptCreateDto dto)
        {
            var result = await _sysDeptService.Add(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 更新部门信息
        /// </summary>
        /// <param name="dto">部门更新信息</param>
        [AdminPermission("sys:dept:edit")]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] DeptUpdateDto dto)
        {
            var result = await _sysDeptService.Update(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 删除部门
        /// </summary>
        /// <param name="id">部门ID</param>
        [AdminPermission("sys:dept:remove")]
        [HttpPost("delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _sysDeptService.Delete(id);
            return Ok();
        }

        /// <summary>
        /// 获取部门树形结构
        /// </summary>
        /// <param name="exclude_id">需要排除的部门ID</param>
        [AdminPermission("sys:dept:query")]
        [HttpGet("tree")]
        public async Task<IActionResult> GetTree([FromQuery] long? exclude_id)
        {
            var result = await _sysDeptService.GetTree(exclude_id);
            return Ok(result);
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
