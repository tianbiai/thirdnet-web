using Microsoft.EntityFrameworkCore;
using ThirdNet.Admin.Cache.View;
using ThirdNet.AdminService.Database.DbContext;

namespace ThirdNet.Admin.Cache
{
    /// <summary>
    /// 缓存数据查询层：通过原生 SQL 查询 PostgreSQL，返回 View 视图模型
    /// </summary>
    public class RedisHandler
    {
        private readonly IDbContextFactory<AdminDbContext> _dbFactory;

        public RedisHandler(IDbContextFactory<AdminDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        /// <summary>
        /// 获取单个用户信息
        /// </summary>
        public async Task<UserView?> GetUser(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT id, user_name, nick_name, dept_id, status, avatar
                        FROM sys_user WHERE id = {0} AND status = 0";
            return await db.Database.SqlQueryRaw<UserView>(sql, id).AsNoTracking().FirstOrDefaultAsync();
        }

        /// <summary>
        /// 获取所有用户字典
        /// </summary>
        public async Task<Dictionary<long, UserView>> GetUserList()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT id, user_name, nick_name, dept_id, status, avatar
                        FROM sys_user WHERE status = 0";
            var list = await db.Database.SqlQueryRaw<UserView>(sql).AsNoTracking().ToListAsync();
            return list.ToDictionary(x => x.id);
        }

        /// <summary>
        /// 获取单个角色信息
        /// </summary>
        public async Task<RoleView?> GetRole(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT id, role_name, role_key, data_scope, status
                        FROM sys_role WHERE id = {0} AND status = 0";
            return await db.Database.SqlQueryRaw<RoleView>(sql, id).AsNoTracking().FirstOrDefaultAsync();
        }

        /// <summary>
        /// 获取所有角色字典
        /// </summary>
        public async Task<Dictionary<long, RoleView>> GetRoleList()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT id, role_name, role_key, data_scope, status
                        FROM sys_role WHERE status = 0";
            var list = await db.Database.SqlQueryRaw<RoleView>(sql).AsNoTracking().ToListAsync();
            return list.ToDictionary(x => x.id);
        }

        /// <summary>
        /// 获取菜单平铺列表（menu_type 转为 ASCII 码对应枚举值）
        /// </summary>
        public async Task<List<MenuView>> GetMenuList()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT id, parent_id, menu_name, ASCII(menu_type) AS menu_type,
                               path, component, permission, icon, order_num, visible, status
                        FROM sys_menu WHERE status = 0 ORDER BY order_num";
            return await db.Database.SqlQueryRaw<MenuView>(sql).AsNoTracking().ToListAsync();
        }

        /// <summary>
        /// 获取角色关联的菜单ID列表
        /// </summary>
        public async Task<List<long>> GetRoleMenuIds(long roleId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT m.id
                        FROM sys_role_menu rm
                        INNER JOIN sys_menu m ON m.id = rm.menu_id AND m.status = 0
                        WHERE rm.role_id = {0}";
            return await db.Database.SqlQueryRaw<long>(sql, roleId).ToListAsync();
        }

        /// <summary>
        /// 获取部门平铺列表
        /// </summary>
        public async Task<List<DeptView>> GetDeptList()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT id, parent_id, dept_name, order_num, leader, status
                        FROM sys_dept WHERE status = 0 ORDER BY order_num";
            return await db.Database.SqlQueryRaw<DeptView>(sql).AsNoTracking().ToListAsync();
        }

        /// <summary>
        /// 获取部门及所有子部门ID列表（递归查询）
        /// </summary>
        public async Task<List<long>> GetDeptChildren(long deptId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"WITH RECURSIVE dept_tree AS (
                            SELECT id FROM sys_dept WHERE id = {0} AND status = 0
                            UNION ALL
                            SELECT d.id FROM sys_dept d
                            INNER JOIN dept_tree dt ON d.parent_id = dt.id
                            WHERE d.status = 0
                        )
                        SELECT id FROM dept_tree";
            return await db.Database.SqlQueryRaw<long>(sql, deptId).ToListAsync();
        }

        /// <summary>
        /// 获取字典数据列表
        /// </summary>
        public async Task<List<DictDataView>> GetDictDataList(string dictType)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT id, dict_type, dict_label, dict_value, dict_sort, css_class, status
                        FROM sys_dict_data WHERE dict_type = {0} AND status = 0
                        ORDER BY dict_sort";
            return await db.Database.SqlQueryRaw<DictDataView>(sql, dictType).AsNoTracking().ToListAsync();
        }

        /// <summary>
        /// 获取用户权限标识列表（通过用户角色关联查菜单权限）
        /// </summary>
        public async Task<List<string>> GetUserPermissions(long userId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var sql = @"SELECT DISTINCT m.permission
                        FROM sys_user_role ur
                        INNER JOIN sys_role_menu rm ON rm.role_id = ur.role_id
                        INNER JOIN sys_menu m ON m.id = rm.menu_id
                        INNER JOIN sys_role r ON r.id = ur.role_id
                        WHERE ur.user_id = {0}
                          AND r.status = 0
                          AND m.status = 0
                          AND m.permission IS NOT NULL
                          AND m.permission != ''";
            return await db.Database.SqlQueryRaw<string>(sql, userId).AsNoTracking().ToListAsync();
        }
    }
}
