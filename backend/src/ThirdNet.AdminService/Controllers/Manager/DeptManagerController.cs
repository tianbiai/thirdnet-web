using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using ThirdNet.Admin.Common.Extensions;
using ThirdNet.AdminService.Auth;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.AdminService.Filters;
using ThirdNet.AdminService.Services;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Controllers.Manager
{
    /// <summary>
    /// 系统部门管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/manager/dept")]
    public class DeptManagerController : ControllerBase
    {
        private readonly SysDeptService _sysDeptService;

        /// <summary>
        /// 初始化系统部门控制器
        /// </summary>
        /// <param name="sysDeptService">系统部门服务</param>
        public DeptManagerController(SysDeptService sysDeptService)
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
        [OperLog(Title = "部门管理", BusinessType = 1)]
        [HttpPost("create")]
        public async Task<IActionResult> Add([FromBody] DeptCreateDto dto)
        {
            var result = await _sysDeptService.Add(dto, User.GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 更新部门信息
        /// </summary>
        /// <param name="dto">部门更新信息</param>
        [AdminPermission("sys:dept:edit")]
        [OperLog(Title = "部门管理", BusinessType = 2)]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] DeptUpdateDto dto)
        {
            var result = await _sysDeptService.Update(dto, User.GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 删除部门
        /// </summary>
        /// <param name="id">部门ID</param>
        [AdminPermission("sys:dept:remove")]
        [OperLog(Title = "部门管理", BusinessType = 3)]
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
    }
}
