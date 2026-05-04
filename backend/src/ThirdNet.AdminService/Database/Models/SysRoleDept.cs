namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 角色-部门关联实体（自定义数据范围时使用）
    /// </summary>
    public class SysRoleDept
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public long role_id { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public long dept_id { get; set; }
    }
}
