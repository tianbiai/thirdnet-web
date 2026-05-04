using Microsoft.Extensions.Logging;
using StackExchange.Redis.Extensions.Core.Abstractions;
using ThirdNet.Admin.Cache.Interfaces;
using ThirdNet.Admin.Cache.View;
using ThirdNet.Admin.Common.Constants;
using ThirdNet.Core.Common;

namespace ThirdNet.Admin.Cache
{
    /// <summary>
    /// 管理后台缓存管理器：继承 RedisCacheManager，实现 ICacheReader + ICacheRefresh
    /// </summary>
    public class CacheManager : RedisCacheManager, ICacheReader, ICacheRefresh
    {
        private readonly RedisHandler _handler;

        /// <summary>TTL: 8小时，用于业务数据（用户、权限）</summary>
        private static readonly TimeSpan _stime8 = TimeSpan.FromHours(8);

        /// <summary>TTL: 24小时，用于参考数据（角色、菜单、部门、字典）</summary>
        private static readonly TimeSpan _stime24 = TimeSpan.FromHours(24);

        public CacheManager(IRedisDatabase redis, ILogger<CacheManager> log, RedisHandler handler) : base(redis, log)
        {
            _handler = handler;
        }

        #region ICacheReader - 读取方法

        /// <summary>
        /// 获取单个用户信息
        /// </summary>
        public Task<UserView?> GetUserInfo(long id)
        {
            return GetSingle<UserView?>(
                $"{AdminCacheKeys.UserPrefix}{id}",
                () => _handler.GetUser(id),
                _stime8);
        }

        /// <summary>
        /// 获取用户字典（全量）
        /// </summary>
        public async Task<Dictionary<long, UserView>> GetUserDic()
        {
            return await GetSingle(
                AdminCacheKeys.UserDic,
                () => _handler.GetUserList(),
                _stime8) ?? new Dictionary<long, UserView>();
        }

        /// <summary>
        /// 获取单个角色信息
        /// </summary>
        public Task<RoleView?> GetRoleInfo(long id)
        {
            return GetSingle<RoleView?>(
                $"{AdminCacheKeys.RolePrefix}{id}",
                () => _handler.GetRole(id),
                _stime24);
        }

        /// <summary>
        /// 获取角色字典（全量）
        /// </summary>
        public async Task<Dictionary<long, RoleView>> GetRoleDic()
        {
            return await GetSingle(
                AdminCacheKeys.RoleDic,
                () => _handler.GetRoleList(),
                _stime24) ?? new Dictionary<long, RoleView>();
        }

        /// <summary>
        /// 获取菜单树（树形结构）
        /// </summary>
        public async Task<List<MenuView>> GetMenuTree()
        {
            var flatList = await GetSingle(
                AdminCacheKeys.MenuTree,
                () => _handler.GetMenuList(),
                _stime24);

            return flatList != null ? BuildMenuTree(flatList) : new List<MenuView>();
        }

        /// <summary>
        /// 获取角色关联的菜单ID列表
        /// </summary>
        public async Task<List<long>> GetRoleMenuIds(long roleId)
        {
            return await GetSingle(
                $"{AdminCacheKeys.RoleMenuPrefix}{roleId}",
                () => _handler.GetRoleMenuIds(roleId),
                _stime24) ?? new List<long>();
        }

        /// <summary>
        /// 获取部门树（树形结构）
        /// </summary>
        public async Task<List<DeptView>> GetDeptTree()
        {
            var flatList = await GetSingle(
                AdminCacheKeys.DeptTree,
                () => _handler.GetDeptList(),
                _stime24);

            return flatList != null ? BuildDeptTree(flatList) : new List<DeptView>();
        }

        /// <summary>
        /// 获取部门及所有子部门ID列表
        /// </summary>
        public async Task<List<long>> GetDeptChildren(long deptId)
        {
            return await GetSingle(
                $"{AdminCacheKeys.DeptChildrenPrefix}{deptId}",
                () => _handler.GetDeptChildren(deptId),
                _stime24) ?? new List<long>();
        }

        /// <summary>
        /// 获取字典数据列表
        /// </summary>
        public async Task<List<DictDataView>> GetDictData(string dictType)
        {
            return await GetSingle(
                $"{AdminCacheKeys.DictPrefix}{dictType}",
                () => _handler.GetDictDataList(dictType),
                _stime24) ?? new List<DictDataView>();
        }

        /// <summary>
        /// 获取用户权限标识列表
        /// </summary>
        public async Task<List<string>> GetUserPermissions(long userId)
        {
            return await GetSingle(
                $"{AdminCacheKeys.PermPrefix}{userId}",
                () => _handler.GetUserPermissions(userId),
                _stime8) ?? new List<string>();
        }

        #endregion

        #region ICacheRefresh - 刷新方法

        /// <summary>
        /// 按ID刷新用户缓存
        /// </summary>
        public async Task RefreshUser(long id)
        {
            var user = await _handler.GetUser(id);
            var key = $"{AdminCacheKeys.UserPrefix}{id}";
            if (user != null)
                await AddOrUpdate(key, user, _stime8);
            else
                await RemoveSingle(key);
        }

        /// <summary>
        /// 刷新用户字典缓存
        /// </summary>
        public async Task RefreshUserDic()
        {
            var dic = await _handler.GetUserList();
            await AddOrUpdate(AdminCacheKeys.UserDic, dic, _stime8);
        }

        /// <summary>
        /// 按ID刷新角色缓存
        /// </summary>
        public async Task RefreshRole(long id)
        {
            var role = await _handler.GetRole(id);
            var key = $"{AdminCacheKeys.RolePrefix}{id}";
            if (role != null)
                await AddOrUpdate(key, role, _stime24);
            else
                await RemoveSingle(key);
        }

        /// <summary>
        /// 刷新角色字典缓存
        /// </summary>
        public async Task RefreshRoleDic()
        {
            var dic = await _handler.GetRoleList();
            await AddOrUpdate(AdminCacheKeys.RoleDic, dic, _stime24);
        }

        /// <summary>
        /// 刷新角色菜单关联缓存
        /// </summary>
        public async Task RefreshRoleMenu(long roleId)
        {
            var menuIds = await _handler.GetRoleMenuIds(roleId);
            var key = $"{AdminCacheKeys.RoleMenuPrefix}{roleId}";
            await AddOrUpdate(key, menuIds, _stime24);
        }

        /// <summary>
        /// 刷新菜单树缓存
        /// </summary>
        public async Task RefreshMenuTree()
        {
            var menuList = await _handler.GetMenuList();
            await AddOrUpdate(AdminCacheKeys.MenuTree, menuList, _stime24);
        }

        /// <summary>
        /// 刷新部门树缓存
        /// </summary>
        public async Task RefreshDeptTree()
        {
            var deptList = await _handler.GetDeptList();
            await AddOrUpdate(AdminCacheKeys.DeptTree, deptList, _stime24);
        }

        /// <summary>
        /// 刷新部门子节点缓存
        /// </summary>
        public async Task RefreshDeptChildren(long deptId)
        {
            var children = await _handler.GetDeptChildren(deptId);
            var key = $"{AdminCacheKeys.DeptChildrenPrefix}{deptId}";
            await AddOrUpdate(key, children, _stime24);
        }

        /// <summary>
        /// 刷新字典数据缓存
        /// </summary>
        public async Task RefreshDictData(string dictType)
        {
            var dictList = await _handler.GetDictDataList(dictType);
            var key = $"{AdminCacheKeys.DictPrefix}{dictType}";
            await AddOrUpdate(key, dictList, _stime24);
        }

        /// <summary>
        /// 刷新用户权限缓存
        /// </summary>
        public async Task RefreshUserPermissions(long userId)
        {
            var permissions = await _handler.GetUserPermissions(userId);
            var key = $"{AdminCacheKeys.PermPrefix}{userId}";
            await AddOrUpdate(key, permissions, _stime8);
        }

        /// <summary>
        /// 移除用户权限缓存
        /// </summary>
        public Task RemovePermissionCache(long userId)
        {
            return RemoveSingle($"{AdminCacheKeys.PermPrefix}{userId}");
        }

        #endregion

        #region 树形结构构建

        /// <summary>
        /// 构建菜单树：将平铺列表组装为树形结构
        /// </summary>
        private static List<MenuView> BuildMenuTree(List<MenuView> flatList)
        {
            var lookup = new Dictionary<long, MenuView>();
            foreach (var item in flatList)
            {
                item.children = new List<MenuView>();
                lookup[item.id] = item;
            }

            var roots = new List<MenuView>();
            foreach (var item in flatList)
            {
                if (item.parent_id == 0 || !lookup.ContainsKey(item.parent_id))
                {
                    roots.Add(item);
                }
                else
                {
                    lookup[item.parent_id].children.Add(item);
                }
            }

            return roots;
        }

        /// <summary>
        /// 构建部门树：将平铺列表组装为树形结构
        /// </summary>
        private static List<DeptView> BuildDeptTree(List<DeptView> flatList)
        {
            var lookup = new Dictionary<long, DeptView>();
            foreach (var item in flatList)
            {
                item.children = new List<DeptView>();
                lookup[item.id] = item;
            }

            var roots = new List<DeptView>();
            foreach (var item in flatList)
            {
                if (item.parent_id == 0 || !lookup.ContainsKey(item.parent_id))
                {
                    roots.Add(item);
                }
                else
                {
                    lookup[item.parent_id].children.Add(item);
                }
            }

            return roots;
        }

        #endregion
    }
}
