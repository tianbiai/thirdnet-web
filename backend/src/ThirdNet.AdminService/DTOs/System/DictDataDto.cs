using ThirdNet.AdminService.DTOs.Common;

namespace ThirdNet.AdminService.DTOs.System
{
    /// <summary>
    /// 字典数据查询条件
    /// </summary>
    public class DictDataQueryDto : PageQueryDto
    {
        /// <summary>
        /// 字典类型标识
        /// </summary>
        public string dict_type { get; set; }

        /// <summary>
        /// 字典标签（模糊查询）
        /// </summary>
        public string dict_label { get; set; }

        /// <summary>
        /// 状态（0=正常 1=停用）
        /// </summary>
        public int? status { get; set; }
    }

    /// <summary>
    /// 新增字典数据
    /// </summary>
    public class DictDataCreateDto
    {
        /// <summary>
        /// 字典类型标识
        /// </summary>
        public string dict_type { get; set; }

        /// <summary>
        /// 字典标签
        /// </summary>
        public string dict_label { get; set; }

        /// <summary>
        /// 字典值
        /// </summary>
        public string dict_value { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int dict_sort { get; set; }

        /// <summary>
        /// 样式属性
        /// </summary>
        public string css_class { get; set; }

        /// <summary>
        /// 状态（0=正常 1=停用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }

    /// <summary>
    /// 修改字典数据
    /// </summary>
    public class DictDataUpdateDto
    {
        /// <summary>
        /// 字典数据ID
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 字典类型标识
        /// </summary>
        public string dict_type { get; set; }

        /// <summary>
        /// 字典标签
        /// </summary>
        public string dict_label { get; set; }

        /// <summary>
        /// 字典值
        /// </summary>
        public string dict_value { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int dict_sort { get; set; }

        /// <summary>
        /// 样式属性
        /// </summary>
        public string css_class { get; set; }

        /// <summary>
        /// 状态（0=正常 1=停用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }
}
