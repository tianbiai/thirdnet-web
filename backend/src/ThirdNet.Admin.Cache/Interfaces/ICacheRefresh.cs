namespace ThirdNet.Admin.Cache.Interfaces
{
    public interface ICacheRefresh
    {
        Task RefreshUser(long id);
        Task RefreshUserDic();
        Task RefreshRole(long id);
        Task RefreshRoleDic();
        Task RefreshRoleMenu(long roleId);
        Task RefreshMenuTree();
        Task RefreshDeptTree();
        Task RefreshDeptChildren(long deptId);
        Task RefreshDictData(string dictType);
        Task RefreshUserPermissions(long userId);
        Task RemovePermissionCache(long userId);
    }
}
