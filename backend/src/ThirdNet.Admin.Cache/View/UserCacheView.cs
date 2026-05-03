namespace ThirdNet.Admin.Cache.View
{
    /// <summary>
    /// 用户缓存视图模型
    /// </summary>
    public class UserCacheView
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string? user_name { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string? nick_name { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string? avatar { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public long dept_id { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }
    }
}
