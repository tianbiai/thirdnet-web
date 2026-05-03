namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 操作日志实体
    /// </summary>
    public class SysOperLog
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 操作模块
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 操作类型（0=其它 1=新增 2=修改 3=删除 4=导出）
        /// </summary>
        public int business_type { get; set; }

        /// <summary>
        /// 请求方法
        /// </summary>
        public string method { get; set; }

        /// <summary>
        /// 请求URL
        /// </summary>
        public string request_url { get; set; }

        /// <summary>
        /// HTTP方法（GET/POST）
        /// </summary>
        public string request_method { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        public string request_param { get; set; }

        /// <summary>
        /// 响应结果
        /// </summary>
        public string response_result { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long? user_id { get; set; }

        /// <summary>
        /// 操作人用户名
        /// </summary>
        public string user_name { get; set; }

        /// <summary>
        /// 操作IP
        /// </summary>
        public string oper_ip { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime oper_time { get; set; }

        /// <summary>
        /// 耗时（毫秒）
        /// </summary>
        public long cost_time { get; set; }

        /// <summary>
        /// 状态（0=正常 1=异常）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string error_msg { get; set; }
    }
}
