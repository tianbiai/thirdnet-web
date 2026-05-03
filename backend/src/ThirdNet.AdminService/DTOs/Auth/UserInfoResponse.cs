using System.Collections.Generic;
using ThirdNet.Admin.Cache.View;

namespace ThirdNet.AdminService.DTOs.Auth
{
    /// <summary>
    /// 当前用户信息响应
    /// </summary>
    public class UserInfoResponse
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string user_name { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string nick_name { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string avatar { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public long dept_id { get; set; }

        /// <summary>
        /// 角色标识列表
        /// </summary>
        public List<string> roles { get; set; }

        /// <summary>
        /// 权限标识列表
        /// </summary>
        public List<string> permissions { get; set; }

        /// <summary>
        /// 菜单列表
        /// </summary>
        public List<MenuView> menus { get; set; }
    }
}
