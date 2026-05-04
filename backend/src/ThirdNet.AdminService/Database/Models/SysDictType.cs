namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 字典类型实体
    /// </summary>
    public class SysDictType
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 字典名称（如"用户状态"）
        /// </summary>
        public string dict_name { get; set; }

        /// <summary>
        /// 字典类型标识（如 sys_user_status）
        /// </summary>
        public string dict_type { get; set; }

        /// <summary>
        /// 状态（0=正常 1=停用）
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
