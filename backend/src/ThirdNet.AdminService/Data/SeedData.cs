using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ThirdNet.Core.AspNetCore;
using ThirdNet.Core.Common;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService
{
    /// <summary>
    /// 种子数据初始化
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// 确保 ThirdNetDbContext 中注册了 AdminService 应用
        /// </summary>
        public static void EnsureApplicationInfo(ThirdNetDbContext context)
        {
            if (!context.ApplicationInfoList.Any(a => a.Application == "admin"))
            {
                context.ApplicationInfoList.Add(new ApplicationInfo
                {
                    Application = "admin",
                    Duration = 60,
                    Key = "admin_key",
                    Iv = "admin_iv",
                    Prekey = "admin",
                    Remark = "ThirdNet 管理后台",
                    Time = DateTime.Now,
                    Version = "1.0",
                    MinVersion = "1.0"
                });
                context.SaveChanges();
            }
        }

        /// <summary>
        /// 确保管理后台基础数据已初始化
        /// </summary>
        public static async Task EnsureAdminSeedData(AdminDbContext context)
        {
            // 仅在数据库为空时初始化
            if (context.SysUsers.Any()) return;

            // 1. 根部门
            var rootDept = new SysDept
            {
                parent_id = 0,
                dept_name = "根部门",
                order_num = 0,
                leader = "admin",
                status = 0,
                created_by = 1,
                created_time = DateTime.Now
            };
            context.SysDepts.Add(rootDept);
            await context.SaveChangesAsync();

            // 2. 超级管理员角色
            var adminRole = new SysRole
            {
                role_name = "超级管理员",
                role_key = "admin",
                role_sort = 1,
                data_scope = (int)Admin.Common.Enums.DataScope.All,
                status = 0,
                created_by = 1,
                created_time = DateTime.Now
            };
            context.SysRoles.Add(adminRole);
            await context.SaveChangesAsync();

            // 3. 系统菜单（系统管理目录 + 6 个菜单 + 按钮权限）
            var menus = CreateSystemMenus();
            context.SysMenus.AddRange(menus);
            await context.SaveChangesAsync();

            // 4. 超级管理员用户（admin / admin123）
            var salt = Guid.NewGuid().ToString("N")[..16];
            var adminUser = new SysUser
            {
                user_name = "admin",
                password_hash = "admin123".ToHexPbkdf2Password(salt),
                salt = salt,
                nick_name = "管理员",
                dept_id = rootDept.id,
                status = 0,
                created_by = 1,
                created_time = DateTime.Now
            };
            context.SysUsers.Add(adminUser);
            await context.SaveChangesAsync();

            // 5. 用户-角色关联
            context.SysUserRoles.Add(new SysUserRole
            {
                user_id = adminUser.id,
                role_id = adminRole.id
            });

            // 6. 角色-菜单关联（admin 角色拥有所有菜单）
            foreach (var menu in menus)
            {
                context.SysRoleMenus.Add(new SysRoleMenu
                {
                    role_id = adminRole.id,
                    menu_id = menu.id
                });
            }

            // 7. 系统字典
            var dictTypes = CreateSystemDictTypes();
            context.SysDictTypes.AddRange(dictTypes);
            await context.SaveChangesAsync();

            var dictDatas = CreateSystemDictData();
            context.SysDictDatas.AddRange(dictDatas);

            await context.SaveChangesAsync();
        }

        /// <summary>
        /// 创建系统管理菜单树
        /// </summary>
        private static List<SysMenu> CreateSystemMenus()
        {
            var menus = new List<SysMenu>();

            // 系统管理目录
            var systemDir = new SysMenu
            {
                parent_id = 0, menu_name = "系统管理", menu_type = "M",
                path = "/system", icon = "setting", order_num = 1, visible = 0, status = 0,
                created_by = 1, created_time = DateTime.Now
            };
            menus.Add(systemDir);
            SetTempId(systemDir, menus.Count);

            // 用户管理
            var userMenu = new SysMenu
            {
                parent_id = systemDir.id, menu_name = "用户管理", menu_type = "C",
                path = "user", component = "system/user/index", permission = "sys:user:list",
                icon = "user", order_num = 1, visible = 0, status = 0,
                created_by = 1, created_time = DateTime.Now
            };
            menus.Add(userMenu);
            SetTempId(userMenu, menus.Count);

            // 用户管理按钮
            AddButtonMenus(menus, userMenu.id, "sys:user", new[] { "查询", "新增", "修改", "删除", "重置密码" },
                new[] { "query", "add", "edit", "remove", "resetPwd" });

            // 角色管理
            var roleMenu = new SysMenu
            {
                parent_id = systemDir.id, menu_name = "角色管理", menu_type = "C",
                path = "role", component = "system/role/index", permission = "sys:role:list",
                icon = "peoples", order_num = 2, visible = 0, status = 0,
                created_by = 1, created_time = DateTime.Now
            };
            menus.Add(roleMenu);
            SetTempId(roleMenu, menus.Count);

            AddButtonMenus(menus, roleMenu.id, "sys:role", new[] { "查询", "新增", "修改", "删除" },
                new[] { "query", "add", "edit", "remove" });

            // 菜单管理
            var menuMenu = new SysMenu
            {
                parent_id = systemDir.id, menu_name = "菜单管理", menu_type = "C",
                path = "menu", component = "system/menu/index", permission = "sys:menu:list",
                icon = "tree-table", order_num = 3, visible = 0, status = 0,
                created_by = 1, created_time = DateTime.Now
            };
            menus.Add(menuMenu);
            SetTempId(menuMenu, menus.Count);

            AddButtonMenus(menus, menuMenu.id, "sys:menu", new[] { "查询", "新增", "修改", "删除" },
                new[] { "query", "add", "edit", "remove" });

            // 部门管理
            var deptMenu = new SysMenu
            {
                parent_id = systemDir.id, menu_name = "部门管理", menu_type = "C",
                path = "dept", component = "system/dept/index", permission = "sys:dept:list",
                icon = "tree", order_num = 4, visible = 0, status = 0,
                created_by = 1, created_time = DateTime.Now
            };
            menus.Add(deptMenu);
            SetTempId(deptMenu, menus.Count);

            AddButtonMenus(menus, deptMenu.id, "sys:dept", new[] { "查询", "新增", "修改", "删除" },
                new[] { "query", "add", "edit", "remove" });

            // 字典管理
            var dictMenu = new SysMenu
            {
                parent_id = systemDir.id, menu_name = "字典管理", menu_type = "C",
                path = "dict", component = "system/dict/index", permission = "sys:dict:list",
                icon = "dict", order_num = 5, visible = 0, status = 0,
                created_by = 1, created_time = DateTime.Now
            };
            menus.Add(dictMenu);
            SetTempId(dictMenu, menus.Count);

            AddButtonMenus(menus, dictMenu.id, "sys:dict", new[] { "查询", "新增", "修改", "删除" },
                new[] { "query", "add", "edit", "remove" });

            // 操作日志
            var logMenu = new SysMenu
            {
                parent_id = systemDir.id, menu_name = "操作日志", menu_type = "C",
                path = "oper-log", component = "system/oper-log/index", permission = "sys:operlog:list",
                icon = "log", order_num = 6, visible = 0, status = 0,
                created_by = 1, created_time = DateTime.Now
            };
            menus.Add(logMenu);
            SetTempId(logMenu, menus.Count);

            // 操作日志按钮
            var logRemoveBtn = new SysMenu
            {
                parent_id = logMenu.id, menu_name = "删除", menu_type = "F",
                permission = "sys:operlog:remove", order_num = 1, visible = 0, status = 0,
                created_by = 1, created_time = DateTime.Now
            };
            menus.Add(logRemoveBtn);

            return menus;
        }

        private static void AddButtonMenus(List<SysMenu> menus, long parentId, string prefix,
            string[] names, string[] keys)
        {
            for (int i = 0; i < names.Length; i++)
            {
                menus.Add(new SysMenu
                {
                    parent_id = parentId,
                    menu_name = names[i],
                    menu_type = "F",
                    permission = $"{prefix}:{keys[i]}",
                    order_num = i + 1,
                    visible = 0,
                    status = 0,
                    created_by = 1,
                    created_time = DateTime.Now
                });
            }
        }

        private static void SetTempId(SysMenu menu, int id)
        {
            // 使用负数作为临时 ID，数据库会自动分配真实 ID
            menu.id = -id;
        }

        /// <summary>
        /// 创建系统字典类型
        /// </summary>
        private static List<SysDictType> CreateSystemDictTypes()
        {
            return new List<SysDictType>
            {
                new() { dict_name = "用户状态", dict_type = "sys_user_status", status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_name = "系统开关", dict_type = "sys_normal_disable", status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_name = "菜单类型", dict_type = "sys_menu_type", status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_name = "数据范围", dict_type = "sys_data_scope", status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_name = "操作类型", dict_type = "sys_oper_type", status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_name = "显示状态", dict_type = "sys_show_hide", status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_name = "是否", dict_type = "sys_yes_no", status = 0, created_by = 1, created_time = DateTime.Now }
            };
        }

        /// <summary>
        /// 创建系统字典数据
        /// </summary>
        private static List<SysDictData> CreateSystemDictData()
        {
            return new List<SysDictData>
            {
                // 用户状态
                new() { dict_type = "sys_user_status", dict_label = "正常", dict_value = "0", dict_sort = 1, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_user_status", dict_label = "停用", dict_value = "1", dict_sort = 2, css_class = "danger", status = 0, created_by = 1, created_time = DateTime.Now },
                // 系统开关
                new() { dict_type = "sys_normal_disable", dict_label = "正常", dict_value = "0", dict_sort = 1, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_normal_disable", dict_label = "停用", dict_value = "1", dict_sort = 2, css_class = "danger", status = 0, created_by = 1, created_time = DateTime.Now },
                // 菜单类型
                new() { dict_type = "sys_menu_type", dict_label = "目录", dict_value = "M", dict_sort = 1, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_menu_type", dict_label = "菜单", dict_value = "C", dict_sort = 2, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_menu_type", dict_label = "按钮", dict_value = "F", dict_sort = 3, status = 0, created_by = 1, created_time = DateTime.Now },
                // 数据范围
                new() { dict_type = "sys_data_scope", dict_label = "全部数据", dict_value = "1", dict_sort = 1, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_data_scope", dict_label = "自定义", dict_value = "2", dict_sort = 2, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_data_scope", dict_label = "本部门", dict_value = "3", dict_sort = 3, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_data_scope", dict_label = "本部门及以下", dict_value = "4", dict_sort = 4, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_data_scope", dict_label = "仅本人", dict_value = "5", dict_sort = 5, status = 0, created_by = 1, created_time = DateTime.Now },
                // 操作类型
                new() { dict_type = "sys_oper_type", dict_label = "其它", dict_value = "0", dict_sort = 1, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_oper_type", dict_label = "新增", dict_value = "1", dict_sort = 2, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_oper_type", dict_label = "修改", dict_value = "2", dict_sort = 3, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_oper_type", dict_label = "删除", dict_value = "3", dict_sort = 4, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_oper_type", dict_label = "导出", dict_value = "4", dict_sort = 5, status = 0, created_by = 1, created_time = DateTime.Now },
                // 显示状态
                new() { dict_type = "sys_show_hide", dict_label = "显示", dict_value = "0", dict_sort = 1, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_show_hide", dict_label = "隐藏", dict_value = "1", dict_sort = 2, status = 0, created_by = 1, created_time = DateTime.Now },
                // 是否
                new() { dict_type = "sys_yes_no", dict_label = "是", dict_value = "Y", dict_sort = 1, status = 0, created_by = 1, created_time = DateTime.Now },
                new() { dict_type = "sys_yes_no", dict_label = "否", dict_value = "N", dict_sort = 2, status = 0, created_by = 1, created_time = DateTime.Now }
            };
        }
    }
}
