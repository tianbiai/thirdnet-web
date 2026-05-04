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
    /// 系统菜单管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/manager/menu")]
    public class MenuManagerController : ControllerBase
    {
        private readonly SysMenuService _sysMenuService;

        /// <summary>
        /// 初始化系统菜单控制器
        /// </summary>
        /// <param name="sysMenuService">系统菜单服务</param>
        public MenuManagerController(SysMenuService sysMenuService)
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
        [OperLog(Title = "菜单管理", BusinessType = 1)]
        [HttpPost("create")]
        public async Task<IActionResult> Add([FromBody] MenuCreateDto dto)
        {
            var result = await _sysMenuService.Add(dto, User.GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 更新菜单信息
        /// </summary>
        /// <param name="dto">菜单更新信息</param>
        [AdminPermission("sys:menu:edit")]
        [OperLog(Title = "菜单管理", BusinessType = 2)]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] MenuUpdateDto dto)
        {
            var result = await _sysMenuService.Update(dto, User.GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 删除菜单
        /// </summary>
        /// <param name="id">菜单ID</param>
        [AdminPermission("sys:menu:remove")]
        [OperLog(Title = "菜单管理", BusinessType = 3)]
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
    }
}
