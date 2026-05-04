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
    /// 系统字典数据管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/manager/dict-data")]
    public class DictDataManagerController : ControllerBase
    {
        private readonly SysDictDataService _sysDictDataService;

        /// <summary>
        /// 初始化系统字典数据控制器
        /// </summary>
        /// <param name="sysDictDataService">系统字典数据服务</param>
        public DictDataManagerController(SysDictDataService sysDictDataService)
        {
            _sysDictDataService = sysDictDataService;
        }

        /// <summary>
        /// 获取字典数据列表
        /// </summary>
        /// <param name="dict_type">字典类型编码</param>
        [AdminPermission("sys:dict:list")]
        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] DictDataQueryDto query)
        {
            var result = await _sysDictDataService.GetList(query);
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
        [OperLog(Title = "字典数据", BusinessType = 1)]
        [HttpPost("create")]
        public async Task<IActionResult> Add([FromBody] DictDataCreateDto dto)
        {
            var result = await _sysDictDataService.Add(dto, User.GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 更新字典数据信息
        /// </summary>
        /// <param name="dto">字典数据更新信息</param>
        [AdminPermission("sys:dict:edit")]
        [OperLog(Title = "字典数据", BusinessType = 2)]
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] DictDataUpdateDto dto)
        {
            await _sysDictDataService.Update(dto, User.GetUserId());
            return Ok();
        }

        /// <summary>
        /// 删除字典数据
        /// </summary>
        /// <param name="id">字典数据ID</param>
        [AdminPermission("sys:dict:remove")]
        [OperLog(Title = "字典数据", BusinessType = 3)]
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
    }
}
