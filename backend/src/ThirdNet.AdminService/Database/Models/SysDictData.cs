namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 字典数据实体
    /// </summary>
    public class SysDictData
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 字典类型标识（关联 sys_dict_type.dict_type）
        /// </summary>
        public string dict_type { get; set; }

        /// <summary>
        /// 字典标签（如"正常"）
        /// </summary>
        public string dict_label { get; set; }

        /// <summary>
        /// 字典值（如 0）
        /// </summary>
        public string dict_value { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int dict_sort { get; set; }

        /// <summary>
        /// 样式属性（前端标签颜色等）
        /// </summary>
        public string css_class { get; set; }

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
