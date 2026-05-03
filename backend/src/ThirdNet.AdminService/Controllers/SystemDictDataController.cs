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
    /// 系统字典数据管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/system/dict/data")]
    public class SystemDictDataController : ControllerBase
    {
        private readonly SysDictDataService _sysDictDataService;

        /// <summary>
        /// 初始化系统字典数据控制器
        /// </summary>
        /// <param name="sysDictDataService">系统字典数据服务</param>
        public SystemDictDataController(SysDictDataService sysDictDataService)
        {
            _sysDictDataService = sysDictDataService;
        }

        /// <summary>
        /// 获取字典数据列表
        /// </summary>
        /// <param name="dict_type">字典类型编码</param>
        [AdminPermission("sys:dict:list")]
        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] string dict_type)
        {
            var result = await _sysDictDataService.GetList(dict_type);
            return Ok(result);
        }

        /// <summary>
        /// 根据ID获取字典数据信息
        /// </summary>
        /// <param name="id">字典数据ID</param>
        [AdminPermission("sys:dict:query")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _sysDictDataService.GetById(id);
            return Ok(result);
        }

        /// <summary>
        /// 新增字典数据
        /// </summary>
        /// <param name="dto">字典数据创建信息</param>
        [AdminPermission("sys:dict:add")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] DictDataCreateDto dto)
        {
            var result = await _sysDictDataService.Add(dto, GetUserIdFromClaims());
            return Ok(result);
        }

        /// <summary>
        /// 更新字典数据信息
        /// </summary>
        /// <param name="dto">字典数据更新信息</param>
        [AdminPermission("sys:dict:edit")]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] DictDataUpdateDto dto)
        {
            await _sysDictDataService.Update(dto, GetUserIdFromClaims());
            return Ok();
        }

        /// <summary>
        /// 删除字典数据
        /// </summary>
        /// <param name="id">字典数据ID</param>
        [AdminPermission("sys:dict:remove")]
        [HttpPost("delete/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _sysDictDataService.Delete(id);
            return Ok();
        }

        /// <summary>
        /// 根据字典类型获取字典数据
        /// </summary>
        /// <param name="dict_type">字典类型编码</param>
        [HttpGet("type/{dict_type}")]
        public async Task<IActionResult> GetByType(string dict_type)
        {
            var result = await _sysDictDataService.GetByType(dict_type);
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
