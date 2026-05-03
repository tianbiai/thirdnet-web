using ThirdNet.AdminService.DTOs.Common;

namespace ThirdNet.AdminService.DTOs.System
{
    /// <summary>
    /// 字典类型查询条件
    /// </summary>
    public class DictTypeQueryDto : PageQueryDto
    {
        /// <summary>
        /// 字典名称（模糊查询）
        /// </summary>
        public string dict_name { get; set; }

        /// <summary>
        /// 字典类型标识（模糊查询）
        /// </summary>
        public string dict_type { get; set; }

        /// <summary>
        /// 状态（0=正常 1=停用）
        /// </summary>
        public int? status { get; set; }
    }

    /// <summary>
    /// 新增字典类型
    /// </summary>
    public class DictTypeCreateDto
    {
        /// <summary>
        /// 字典名称
        /// </summary>
        public string dict_name { get; set; }

        /// <summary>
        /// 字典类型标识
        /// </summary>
        public string dict_type { get; set; }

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
    /// 修改字典类型
    /// </summary>
    public class DictTypeUpdateDto
    {
        /// <summary>
        /// 字典类型ID
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        public string dict_name { get; set; }

        /// <summary>
        /// 字典类型标识
        /// </summary>
        public string dict_type { get; set; }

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
