namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 用户-角色关联实体
    /// </summary>
    public class SysUserRole
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long user_id { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public long role_id { get; set; }
    }
}
