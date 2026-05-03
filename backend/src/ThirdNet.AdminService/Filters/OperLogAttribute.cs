using System;

namespace ThirdNet.AdminService.Filters
{
    /// <summary>
    /// 操作日志记录特性：标记接口方法以自动记录操作日志
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class OperLogAttribute : Attribute
    {
        /// <summary>
        /// 操作模块标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 业务类型（0=其它 1=新增 2=修改 3=删除 4=导出）
        /// </summary>
        public int BusinessType { get; set; }
    }
}
