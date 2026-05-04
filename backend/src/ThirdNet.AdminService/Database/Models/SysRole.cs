namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 系统角色实体
    /// </summary>
    public class SysRole
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string role_name { get; set; }

        /// <summary>
        /// 角色标识（如 admin）
        /// </summary>
        public string role_key { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int role_sort { get; set; }

        /// <summary>
        /// 数据范围（1=全部 2=自定义 3=本部门 4=本部门及以下 5=仅本人）
        /// </summary>
        public int data_scope { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public long created_by { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime created_time { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public long? updated_by { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? updated_time { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }
}
