using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThirdNet.Admin.Cache.Interfaces;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;
using ThirdNet.AdminService.DTOs.System;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService.Services
{
    /// <summary>
    /// 系统菜单服务：处理菜单的增删改查、树形结构构建等业务逻辑
    /// </summary>
    public class SysMenuService
    {
        private readonly IDbContextFactory<AdminDbContext> _dbFactory;
        private readonly ICacheReader _cacheReader;
        private readonly ICacheRefresh _cacheRefresh;

        /// <summary>
        /// 初始化系统菜单服务
        /// </summary>
        public SysMenuService(
            IDbContextFactory<AdminDbContext> dbFactory,
            ICacheReader cacheReader,
            ICacheRefresh cacheRefresh)
        {
            _dbFactory = dbFactory;
            _cacheReader = cacheReader;
            _cacheRefresh = cacheRefresh;
        }

        /// <summary>
        /// 获取菜单平铺列表（所有菜单按order_num排序）
        /// </summary>
        public async Task<List<SysMenu>> GetList()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询所有菜单并按排序号排序
            var list = await db.SysMenus
                .AsNoTracking()
                .OrderBy(m => m.order_num)
                .ToListAsync();

            return list;
        }

        /// <summary>
        /// 根据ID获取菜单详情
        /// </summary>
        public async Task<SysMenu> GetById(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询菜单
            var menu = await db.SysMenus.AsNoTracking().FirstOrDefaultAsync(m => m.id == id);
            if (menu == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "菜单不存在");
            }

            return menu;
        }

        /// <summary>
        /// 新增菜单
        /// </summary>
        public async Task<object> Add(MenuCreateDto dto, long createdBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 创建菜单实体
            var menu = new SysMenu
            {
                parent_id = dto.parent_id,
                menu_name = dto.menu_name,
                menu_type = dto.menu_type,
                path = dto.path,
                component = dto.component,
                permission = dto.permission,
                icon = dto.icon,
                order_num = dto.order_num,
                visible = dto.visible,
                status = dto.status,
                remark = dto.remark,
                created_by = createdBy,
                created_time = DateTime.Now
            };

            db.SysMenus.Add(menu);
            await db.SaveChangesAsync();

            // 刷新菜单树缓存
            await _cacheRefresh.RefreshMenuTree();

            return new { menu.id };
        }

        /// <summary>
        /// 修改菜单信息
        /// </summary>
        public async Task<object> Update(MenuUpdateDto dto, long updatedBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询菜单
            var menu = await db.SysMenus.FirstOrDefaultAsync(m => m.id == dto.id);
            if (menu == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "菜单不存在");
            }

            // 更新菜单字段
            menu.parent_id = dto.parent_id;
            menu.menu_name = dto.menu_name;
            menu.menu_type = dto.menu_type;
            menu.path = dto.path;
            menu.component = dto.component;
            menu.permission = dto.permission;
            menu.icon = dto.icon;
            menu.order_num = dto.order_num;
            menu.visible = dto.visible;
            menu.status = dto.status;
            menu.remark = dto.remark;
            menu.updated_by = updatedBy;
            menu.updated_time = DateTime.Now;

            await db.SaveChangesAsync();

            // 刷新菜单树缓存
            await _cacheRefresh.RefreshMenuTree();

            return new { menu.id };
        }

        /// <summary>
        /// 删除菜单：检查是否有子菜单，有则拒绝删除
        /// </summary>
        public async Task Delete(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询菜单
            var menu = await db.SysMenus.FirstOrDefaultAsync(m => m.id == id);
            if (menu == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "菜单不存在");
            }

            // 检查是否有子菜单
            var hasChildren = await db.SysMenus.AnyAsync(m => m.parent_id == id);
            if (hasChildren)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "存在子菜单，无法删除");
            }

            // 删除此菜单关联的角色菜单关联
            var roleMenus = await db.SysRoleMenus.Where(rm => rm.menu_id == id).ToListAsync();
            db.SysRoleMenus.RemoveRange(roleMenus);

            // 删除菜单
            db.SysMenus.Remove(menu);
            await db.SaveChangesAsync();

            // 刷新菜单树缓存
            await _cacheRefresh.RefreshMenuTree();
        }

        /// <summary>
        /// 获取菜单树形结构（优先从缓存获取，否则从数据库构建）
        /// </summary>
        public async Task<List<object>> GetTree()
        {
            // 优先从缓存获取
            var cachedTree = await _cacheReader.GetMenuTree();
            if (cachedTree != null && cachedTree.Any())
            {
                return ConvertToTreeNodes(cachedTree);
            }

            // 缓存未命中，从数据库构建
            await using var db = await _dbFactory.CreateDbContextAsync();
            var flatList = await db.SysMenus
                .AsNoTracking()
                .OrderBy(m => m.order_num)
                .ToListAsync();

            return ConvertToTreeNodes(flatList);
        }

        /// <summary>
        /// 将菜单平铺列表转换为前端需要的树形匿名对象（O(N)）
        /// </summary>
        private List<object> ConvertToTreeNodes(List<SysMenu> flatList)
        {
            var lookup = flatList.ToLookup(m => m.parent_id);
            return BuildMenuTree(0, lookup);
        }

        private List<object> BuildMenuTree(long parentId, ILookup<long, SysMenu> lookup)
        {
            var result = new List<object>();
            foreach (var menu in lookup[parentId].OrderBy(m => m.order_num))
            {
                result.Add(new
                {
                    menu.id,
                    menu.parent_id,
                    menu.menu_name,
                    menu.menu_type,
                    menu.path,
                    menu.component,
                    menu.permission,
                    menu.icon,
                    menu.order_num,
                    menu.visible,
                    menu.status,
                    children = BuildMenuTree(menu.id, lookup)
                });
            }
            return result;
        }

        /// <summary>
        /// 将MenuView列表转换为前端需要的树形匿名对象
        /// </summary>
        private List<object> ConvertToTreeNodes(List<ThirdNet.Admin.Cache.View.MenuView> menus)
        {
            var result = new List<object>();
            foreach (var menu in menus)
            {
                result.Add(new
                {
                    menu.id,
                    menu.parent_id,
                    menu_name = menu.menu_name,
                    menu_type = menu.menu_type == 0 ? "M" : (menu.menu_type == 1 ? "C" : "F"),
                    menu.path,
                    menu.component,
                    menu.permission,
                    menu.icon,
                    menu.order_num,
                    menu.visible,
                    menu.status,
                    children = menu.children != null ? ConvertToTreeNodes(menu.children) : new List<object>()
                });
            }
            return result;
        }
    }
}
