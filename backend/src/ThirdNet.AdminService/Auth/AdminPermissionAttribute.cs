using System;

namespace ThirdNet.AdminService.Auth
{
    /// <summary>
    /// 管理后台权限特性：标记接口或控制器需要特定权限
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class AdminPermissionAttribute : Attribute
    {
        /// <summary>
        /// 权限标识（如 sys:user:list）
        /// </summary>
        public string Permission { get; }

        /// <summary>
        /// 初始化权限特性
        /// </summary>
        /// <param name="permission">权限标识</param>
        public AdminPermissionAttribute(string permission) => Permission = permission;
    }
}
