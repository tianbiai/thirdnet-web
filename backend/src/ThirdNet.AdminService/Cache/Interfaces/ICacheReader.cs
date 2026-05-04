using ThirdNet.Admin.Cache.View;

namespace ThirdNet.Admin.Cache.Interfaces
{
    public interface ICacheReader
    {
        Task<UserView?> GetUserInfo(long id);
        Task<Dictionary<long, UserView>> GetUserDic();
        Task<RoleView?> GetRoleInfo(long id);
        Task<Dictionary<long, RoleView>> GetRoleDic();
        Task<List<MenuView>> GetMenuTree();
        Task<List<long>> GetRoleMenuIds(long roleId);
        Task<List<DeptView>> GetDeptTree();
        Task<List<long>> GetDeptChildren(long deptId);
        Task<List<DictDataView>> GetDictData(string dictType);
        Task<List<string>> GetUserPermissions(long userId);
    }
}
