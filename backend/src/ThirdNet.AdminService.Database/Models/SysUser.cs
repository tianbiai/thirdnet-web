using ThirdNet.Admin.Common.Interfaces;

namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 系统用户实体
    /// </summary>
    public class SysUser : IDataScope
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 用户名（登录名）
        /// </summary>
        public string user_name { get; set; }

        /// <summary>
        /// 密码哈希
        /// </summary>
        public string password_hash { get; set; }

        /// <summary>
        /// 密码盐值
        /// </summary>
        public string salt { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string nick_name { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 头像路径
        /// </summary>
        public string avatar { get; set; }

        /// <summary>
        /// 所属部门ID
        /// </summary>
        public long dept_id { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 最后登录IP
        /// </summary>
        public string login_ip { get; set; }

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? login_date { get; set; }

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

        /// <summary>
        /// IDataScope 接口：部门ID
        /// </summary>
        long IDataScope.DeptId => dept_id;

        /// <summary>
        /// IDataScope 接口：创建人
        /// </summary>
        long IDataScope.CreatedBy => created_by;
    }
}
