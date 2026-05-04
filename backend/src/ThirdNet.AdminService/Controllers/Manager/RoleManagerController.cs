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
    /// 系统角色管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/manager/role")]
    public class RoleManagerController : ControllerBase
    {
        private readonly SysRoleService _sysRoleService;

        /// <summary>
        /// 初始化系统角色控制器
        /// </summary>
        /// <param name="sysRoleService">系统角色服务</param>
        public RoleManagerController(SysRoleService sysRoleService)
        {
            _sysRoleService = sysRoleService;
        }

        /// <summary>
        /// 获取角色列表
        /// </summary>
        /// <param name="query">角色查询条件</param>
        [AdminPermission("sys:role:list")]
        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] RoleQueryDto query)
        {
            var result = await _sysRoleService.GetList(query);
            return Ok(result);
        }

        /// <summary>
        /// 根据ID获取角色信息
        /// </summary>
        /// <param name="id">角色ID</param>
        [AdminPermission("sys:role:query")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _sysRoleService.GetById(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增角色
        /// </summary>
        /// <param name="dto">角色创建信息</param>
        [AdminPermission("sys:role:add")]
        [OperLog(Title = "角色管理", BusinessType = 1)]
        [HttpPost("create")]
        public async Task<IActionResult> Add([FromBody] RoleCreateDto dto)
        {
            var result = await _sysRoleService.Add(dto, User.GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 更新角色信息
        /// </summary>
        /// <param name="dto">角色更新信息</param>
        [AdminPermission("sys:role:edit")]
        [OperLog(Title = "角色管理", BusinessType = 2)]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] RoleUpdateDto dto)
        {
            var result = await _sysRoleService.Update(dto, User.GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="id">角色ID</param>
        [AdminPermission("sys:role:remove")]
        [OperLog(Title = "角色管理", BusinessType = 3)]
        [HttpPost("delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _sysRoleService.Delete(id);
            return Ok();
        }

        /// <summary>
        /// 更新角色数据权限范围
        /// </summary>
        /// <param name="dto">数据权限信息</param>
        [AdminPermission("sys:role:edit")]
        [OperLog(Title = "角色管理", BusinessType = 2)]
        [HttpPost("data-scope")]
        public async Task<IActionResult> UpdateDataScope([FromBody] DataScopeDto dto)
        {
            await _sysRoleService.UpdateDataScope(dto);
            return Ok();
        }

        /// <summary>
        /// 获取角色下拉选项列表
        /// </summary>
        [AdminPermission("sys:role:list")]
        [HttpGet("options")]
        public async Task<IActionResult> GetOptions()
        {
            var result = await _sysRoleService.GetOptionSelect();
            return Ok(result);
        }

        /// <summary>
        /// 分配角色菜单权限
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <param name="dto">菜单分配信息</param>
        [AdminPermission("sys:role:edit")]
        [OperLog(Title = "角色管理", BusinessType = 2)]
        [HttpPost("{id}/menus")]
        public async Task<IActionResult> AssignMenus(long id, [FromBody] AssignMenusDto dto)
        {
            await _sysRoleService.AssignMenus(id, dto);
            return Ok();
        }
    }
}
