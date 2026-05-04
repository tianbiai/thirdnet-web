using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using ThirdNet.AdminService.Auth;
using ThirdNet.AdminService.Services;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Controllers.Manager
{
    /// <summary>
    /// 通用接口
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/manager/common")]
    public class CommonManagerController : ControllerBase
    {
        private readonly CommonService _commonService;

        /// <summary>
        /// 初始化通用控制器
        /// </summary>
        /// <param name="commonService">通用服务</param>
        public CommonManagerController(CommonService commonService)
        {
            _commonService = commonService;
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="file">上传的文件</param>
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            var result = await _commonService.Upload(file);
            return Ok(result);
        }

        /// <summary>
        /// 下载文件
        /// </summary>
        /// <param name="file_name">文件名称</param>
        [HttpGet("download")]
        public IActionResult Download([FromQuery] string file_name)
        {
            var result = _commonService.Download(file_name);
            return result;
        }
    }
}
