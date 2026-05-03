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
    /// 系统菜单管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/system/menu")]
    public class SystemMenuController : ControllerBase
    {
        private readonly SysMenuService _sysMenuService;

        /// <summary>
        /// 初始化系统菜单控制器
        /// </summary>
        /// <param name="sysMenuService">系统菜单服务</param>
        public SystemMenuController(SysMenuService sysMenuService)
        {
            _sysMenuService = sysMenuService;
        }

        /// <summary>
        /// 获取菜单列表
        /// </summary>
        [AdminPermission("sys:menu:list")]
        [HttpGet("list")]
        public async Task<IActionResult> GetList()
        {
            var result = await _sysMenuService.GetList();
            return Ok(result);
        }

        /// <summary>
        /// 根据ID获取菜单信息
        /// </summary>
        /// <param name="id">菜单ID</param>
        [AdminPermission("sys:menu:query")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _sysMenuService.GetById(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增菜单
        /// </summary>
        /// <param name="dto">菜单创建信息</param>
        [AdminPermission("sys:menu:add")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] MenuCreateDto dto)
        {
            var result = await _sysMenuService.Add(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 更新菜单信息
        /// </summary>
        /// <param name="dto">菜单更新信息</param>
        [AdminPermission("sys:menu:edit")]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] MenuUpdateDto dto)
        {
            var result = await _sysMenuService.Update(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 删除菜单
        /// </summary>
        /// <param name="id">菜单ID</param>
        [AdminPermission("sys:menu:remove")]
        [HttpPost("delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _sysMenuService.Delete(id);
            return Ok();
        }

        /// <summary>
        /// 获取菜单树形结构
        /// </summary>
        [AdminPermission("sys:menu:query")]
        [HttpGet("tree")]
        public async Task<IActionResult> GetTree()
        {
            var result = await _sysMenuService.GetTree();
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
