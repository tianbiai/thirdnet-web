namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 角色-菜单关联实体
    /// </summary>
    public class SysRoleMenu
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
        /// 菜单ID
        /// </summary>
        public long menu_id { get; set; }
    }
}
