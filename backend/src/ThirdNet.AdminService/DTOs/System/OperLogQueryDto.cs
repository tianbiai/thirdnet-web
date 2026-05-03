using ThirdNet.AdminService.DTOs.Common;

namespace ThirdNet.AdminService.DTOs.System
{
    /// <summary>
    /// 操作日志查询条件
    /// </summary>
    public class OperLogQueryDto : PageQueryDto
    {
        /// <summary>
        /// 操作模块（模糊查询）
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 操作类型（0=其它 1=新增 2=修改 3=删除 4=导出）
        /// </summary>
        public int? business_type { get; set; }

        /// <summary>
        /// 操作人用户名（模糊查询）
        /// </summary>
        public string user_name { get; set; }

        /// <summary>
        /// 状态（0=正常 1=异常）
        /// </summary>
        public int? status { get; set; }
    }
}
