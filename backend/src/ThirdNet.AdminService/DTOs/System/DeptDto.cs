namespace ThirdNet.AdminService.DTOs.System
{
    /// <summary>
    /// 新增部门
    /// </summary>
    public class DeptCreateDto
    {
        /// <summary>
        /// 父部门ID（0=顶级）
        /// </summary>
        public long parent_id { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string dept_name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int order_num { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string leader { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }

    /// <summary>
    /// 修改部门
    /// </summary>
    public class DeptUpdateDto
    {
        /// <summary>
        /// 部门ID
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 父部门ID（0=顶级）
        /// </summary>
        public long parent_id { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string dept_name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int order_num { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string leader { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }
}
