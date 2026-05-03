namespace ThirdNet.Admin.Common.Constants
{
    /// <summary>
    /// 管理后台权限标识常量
    /// </summary>
    public static class AdminPermissions
    {
        public const string UserList = "sys:user:list";
        public const string UserQuery = "sys:user:query";
        public const string UserAdd = "sys:user:add";
        public const string UserEdit = "sys:user:edit";
        public const string UserRemove = "sys:user:remove";
        public const string UserResetPwd = "sys:user:resetPwd";

        public const string RoleList = "sys:role:list";
        public const string RoleQuery = "sys:role:query";
        public const string RoleAdd = "sys:role:add";
        public const string RoleEdit = "sys:role:edit";
        public const string RoleRemove = "sys:role:remove";

        public const string MenuList = "sys:menu:list";
        public const string MenuQuery = "sys:menu:query";
        public const string MenuAdd = "sys:menu:add";
        public const string MenuEdit = "sys:menu:edit";
        public const string MenuRemove = "sys:menu:remove";

        public const string DeptList = "sys:dept:list";
        public const string DeptQuery = "sys:dept:query";
        public const string DeptAdd = "sys:dept:add";
        public const string DeptEdit = "sys:dept:edit";
        public const string DeptRemove = "sys:dept:remove";

        public const string DictList = "sys:dict:list";
        public const string DictQuery = "sys:dict:query";
        public const string DictAdd = "sys:dict:add";
        public const string DictEdit = "sys:dict:edit";
        public const string DictRemove = "sys:dict:remove";

        public const string OperLogList = "sys:operlog:list";
        public const string OperLogRemove = "sys:operlog:remove";
    }

    /// <summary>
    /// 管理后台缓存键常量
    /// </summary>
    public static class AdminCacheKeys
    {
        public const string UserPrefix = "admin.user.";
        public const string UserDic = "admin.user.dic";
        public const string RolePrefix = "admin.role.";
        public const string RoleDic = "admin.role.dic";
        public const string RoleMenuPrefix = "admin.role.menu.";
        public const string MenuTree = "admin.menu.tree";
        public const string MenuPrefix = "admin.menu.";
        public const string DeptTree = "admin.dept.tree";
        public const string DeptChildrenPrefix = "admin.dept.children.";
        public const string PermPrefix = "admin.perm.";
        public const string DictPrefix = "admin.dict.";
    }
}
