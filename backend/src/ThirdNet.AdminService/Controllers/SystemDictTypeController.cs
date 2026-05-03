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
    /// 系统字典类型管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/system/dict/type")]
    public class SystemDictTypeController : ControllerBase
    {
        private readonly SysDictTypeService _sysDictTypeService;

        /// <summary>
        /// 初始化系统字典类型控制器
        /// </summary>
        /// <param name="sysDictTypeService">系统字典类型服务</param>
        public SystemDictTypeController(SysDictTypeService sysDictTypeService)
        {
            _sysDictTypeService = sysDictTypeService;
        }

        /// <summary>
        /// 获取字典类型列表
        /// </summary>
        /// <param name="query">字典类型查询条件</param>
        [AdminPermission("sys:dict:list")]
        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] DictTypeQueryDto query)
        {
            var result = await _sysDictTypeService.GetList(query);
            return Ok(result);
        }

        /// <summary>
        /// 根据ID获取字典类型信息
        /// </summary>
        /// <param name="id">字典类型ID</param>
        [AdminPermission("sys:dict:query")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _sysDictTypeService.GetById(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增字典类型
        /// </summary>
        /// <param name="dto">字典类型创建信息</param>
        [AdminPermission("sys:dict:add")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] DictTypeCreateDto dto)
        {
            var result = await _sysDictTypeService.Add(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 更新字典类型信息
        /// </summary>
        /// <param name="dto">字典类型更新信息</param>
        [AdminPermission("sys:dict:edit")]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] DictTypeUpdateDto dto)
        {
            await _sysDictTypeService.Update(dto, GetUserIdFromClaims());
            return Ok();
        }

        /// <summary>
        /// 删除字典类型
        /// </summary>
        /// <param name="id">字典类型ID</param>
        [AdminPermission("sys:dict:remove")]
        [HttpPost("delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _sysDictTypeService.Delete(id);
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
