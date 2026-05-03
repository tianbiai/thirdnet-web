using System;

namespace ThirdNet.AdminService.Auth
{
    /// <summary>
    /// 跳过管理后台权限检查特性：标记后该接口或控制器不执行权限校验
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class NoAdminPermissionAttribute : Attribute { }
}
