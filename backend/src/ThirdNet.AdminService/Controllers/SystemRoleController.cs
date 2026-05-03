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
    /// 系统角色管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/system/role")]
    public class SystemRoleController : ControllerBase
    {
        private readonly SysRoleService _sysRoleService;

        /// <summary>
        /// 初始化系统角色控制器
        /// </summary>
        /// <param name="sysRoleService">系统角色服务</param>
        public SystemRoleController(SysRoleService sysRoleService)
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
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] RoleCreateDto dto)
        {
            var result = await _sysRoleService.Add(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 更新角色信息
        /// </summary>
        /// <param name="dto">角色更新信息</param>
        [AdminPermission("sys:role:edit")]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] RoleUpdateDto dto)
        {
            var result = await _sysRoleService.Update(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="id">角色ID</param>
        [AdminPermission("sys:role:remove")]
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
        [HttpGet("optionselect")]
        public async Task<IActionResult> GetOptionSelect()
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
        [HttpPost("{id}/menus")]
        public async Task<IActionResult> AssignMenus(long id, [FromBody] AssignMenusDto dto)
        {
            await _sysRoleService.AssignMenus(id, dto);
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
