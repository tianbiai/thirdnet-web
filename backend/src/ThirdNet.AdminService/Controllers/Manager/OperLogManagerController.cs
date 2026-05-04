using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using ThirdNet.AdminService.Auth;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.AdminService.Filters;
using ThirdNet.AdminService.Services;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Controllers.Manager
{
    /// <summary>
    /// 系统操作日志管理接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/manager/oper-log")]
    public class OperLogManagerController : ControllerBase
    {
        private readonly SysOperLogService _sysOperLogService;

        /// <summary>
        /// 初始化系统操作日志控制器
        /// </summary>
        /// <param name="sysOperLogService">系统操作日志服务</param>
        public OperLogManagerController(SysOperLogService sysOperLogService)
        {
            _sysOperLogService = sysOperLogService;
        }

        /// <summary>
        /// 获取操作日志列表
        /// </summary>
        /// <param name="query">操作日志查询条件</param>
        [AdminPermission("sys:operlog:list")]
        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] OperLogQueryDto query)
        {
            var result = await _sysOperLogService.GetList(query);
            return Ok(result);
        }

        /// <summary>
        /// 批量删除操作日志
        /// </summary>
        /// <param name="ids">逗号分隔的日志ID</param>
        [AdminPermission("sys:operlog:remove")]
        [OperLog(Title = "操作日志", BusinessType = 3)]
        [HttpPost("delete/{ids}")]
        public async Task<IActionResult> Delete(string ids)
        {
            await _sysOperLogService.Delete(ids);
            return Ok();
        }

        /// <summary>
        /// 清空操作日志
        /// </summary>
        [AdminPermission("sys:operlog:remove")]
        [OperLog(Title = "操作日志", BusinessType = 3)]
        [HttpPost("clean")]
        public async Task<IActionResult> Clean()
        {
            await _sysOperLogService.Clean();
            return Ok();
        }
    }
}
