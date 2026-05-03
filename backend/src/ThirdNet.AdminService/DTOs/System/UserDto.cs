using System.Collections.Generic;
using ThirdNet.AdminService.DTOs.Common;

namespace ThirdNet.AdminService.DTOs.System
{
    /// <summary>
    /// 用户查询条件
    /// </summary>
    public class UserQueryDto : PageQueryDto
    {
        /// <summary>
        /// 用户名（模糊查询）
        /// </summary>
        public string user_name { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public long? dept_id { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int? status { get; set; }
    }

    /// <summary>
    /// 新增用户
    /// </summary>
    public class UserCreateDto
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string user_name { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string password { get; set; }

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
        /// 部门ID
        /// </summary>
        public long dept_id { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 角色ID列表
        /// </summary>
        public List<long> role_ids { get; set; }
    }

    /// <summary>
    /// 修改用户
    /// </summary>
    public class UserUpdateDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long id { get; set; }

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
        /// 部门ID
        /// </summary>
        public long dept_id { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 角色ID列表
        /// </summary>
        public List<long> role_ids { get; set; }
    }

    /// <summary>
    /// 重置密码
    /// </summary>
    public class ResetPasswordDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long user_id { get; set; }

        /// <summary>
        /// 新密码
        /// </summary>
        public string new_password { get; set; }
    }

    /// <summary>
    /// 修改密码
    /// </summary>
    public class ChangePasswordDto
    {
        /// <summary>
        /// 旧密码
        /// </summary>
        public string old_password { get; set; }

        /// <summary>
        /// 新密码
        /// </summary>
        public string new_password { get; set; }
    }

    /// <summary>
    /// 修改个人信息
    /// </summary>
    public class UpdateProfileDto
    {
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
    }

    /// <summary>
    /// 分配用户角色
    /// </summary>
    public class AssignRolesDto
    {
        /// <summary>
        /// 角色ID列表
        /// </summary>
        public List<long> role_ids { get; set; }
    }
}
