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
    /// 系统部门服务：处理部门的增删改查、树形结构构建等业务逻辑
    /// </summary>
    public class SysDeptService
    {
        private readonly IDbContextFactory<AdminDbContext> _dbFactory;
        private readonly ICacheReader _cacheReader;
        private readonly ICacheRefresh _cacheRefresh;

        /// <summary>
        /// 初始化系统部门服务
        /// </summary>
        public SysDeptService(
            IDbContextFactory<AdminDbContext> dbFactory,
            ICacheReader cacheReader,
            ICacheRefresh cacheRefresh)
        {
            _dbFactory = dbFactory;
            _cacheReader = cacheReader;
            _cacheRefresh = cacheRefresh;
        }

        /// <summary>
        /// 获取部门平铺列表
        /// </summary>
        public async Task<List<SysDept>> GetList()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询所有部门并按排序号排序
            var list = await db.SysDepts
                .AsNoTracking()
                .OrderBy(d => d.order_num)
                .ToListAsync();

            return list;
        }

        /// <summary>
        /// 根据ID获取部门详情
        /// </summary>
        public async Task<SysDept> GetById(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询部门
            var dept = await db.SysDepts.AsNoTracking().FirstOrDefaultAsync(d => d.id == id);
            if (dept == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "部门不存在");
            }

            return dept;
        }

        /// <summary>
        /// 新增部门
        /// </summary>
        public async Task<object> Add(DeptCreateDto dto, long createdBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 创建部门实体
            var dept = new SysDept
            {
                parent_id = dto.parent_id,
                dept_name = dto.dept_name,
                order_num = dto.order_num,
                leader = dto.leader,
                phone = dto.phone,
                email = dto.email,
                status = dto.status,
                remark = dto.remark,
                created_by = createdBy,
                created_time = DateTime.Now
            };

            db.SysDepts.Add(dept);
            await db.SaveChangesAsync();

            // 刷新部门树缓存
            await _cacheRefresh.RefreshDeptTree();

            return new { dept.id };
        }

        /// <summary>
        /// 修改部门信息
        /// </summary>
        public async Task<object> Update(DeptUpdateDto dto, long updatedBy)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询部门
            var dept = await db.SysDepts.FirstOrDefaultAsync(d => d.id == dto.id);
            if (dept == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "部门不存在");
            }

            // 更新部门字段
            dept.parent_id = dto.parent_id;
            dept.dept_name = dto.dept_name;
            dept.order_num = dto.order_num;
            dept.leader = dto.leader;
            dept.phone = dto.phone;
            dept.email = dto.email;
            dept.status = dto.status;
            dept.remark = dto.remark;
            dept.updated_by = updatedBy;
            dept.updated_time = DateTime.Now;

            await db.SaveChangesAsync();

            // 刷新部门树缓存
            await _cacheRefresh.RefreshDeptTree();

            return new { dept.id };
        }

        /// <summary>
        /// 删除部门：检查是否有子部门或关联用户
        /// </summary>
        public async Task Delete(long id)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询部门
            var dept = await db.SysDepts.FirstOrDefaultAsync(d => d.id == id);
            if (dept == null)
            {
                throw new WebApiException(HttpStatusCode.NotFound, "部门不存在");
            }

            // 检查是否有子部门
            var hasChildren = await db.SysDepts.AnyAsync(d => d.parent_id == id);
            if (hasChildren)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "存在子部门，无法删除");
            }

            // 检查是否有用户关联此部门
            var hasUsers = await db.SysUsers.AnyAsync(u => u.dept_id == id);
            if (hasUsers)
            {
                throw new WebApiException(HttpStatusCode.BadRequest, "该部门下存在用户，无法删除");
            }

            // 删除部门
            db.SysDepts.Remove(dept);
            await db.SaveChangesAsync();

            // 刷新部门树缓存和子部门缓存
            await _cacheRefresh.RefreshDeptTree();
            await _cacheRefresh.RefreshDeptChildren(id);
        }

        /// <summary>
        /// 获取部门树形结构，支持排除指定节点及其子节点
        /// </summary>
        public async Task<List<object>> GetTree(long? excludeId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // 查询所有部门
            var allDepts = await db.SysDepts
                .AsNoTracking()
                .OrderBy(d => d.order_num)
                .ToListAsync();

            // 如果需要排除某个节点，先收集需要排除的ID集合
            var excludeIds = new HashSet<long>();
            if (excludeId.HasValue && excludeId.Value > 0)
            {
                excludeIds.Add(excludeId.Value);
                CollectChildrenIds(excludeId.Value, allDepts, excludeIds);
            }

            // 过滤掉需要排除的节点
            var filteredDepts = allDepts.Where(d => !excludeIds.Contains(d.id)).ToList();

            // 构建树形结构
            var tree = BuildTree(filteredDepts);
            return ConvertToTreeNodes(tree);
        }

        /// <summary>
        /// 递归收集指定部门的所有子部门ID
        /// </summary>
        private void CollectChildrenIds(long parentId, List<SysDept> allDepts, HashSet<long> result)
        {
            var children = allDepts.Where(d => d.parent_id == parentId).ToList();
            foreach (var child in children)
            {
                result.Add(child.id);
                CollectChildrenIds(child.id, allDepts, result);
            }
        }

        /// <summary>
        /// 构建部门树形结构
        /// </summary>
        private List<SysDept> BuildTree(List<SysDept> flatList)
        {
            var lookup = flatList.ToLookup(d => d.parent_id);
            var roots = flatList.Where(d => d.parent_id == 0).OrderBy(d => d.order_num).ToList();
            foreach (var root in roots)
            {
                AttachChildren(root, lookup);
            }
            return roots;
        }

        /// <summary>
        /// 递归附加子部门
        /// </summary>
        private void AttachChildren(SysDept parent, ILookup<long, SysDept> lookup)
        {
            var children = lookup[parent.id].OrderBy(d => d.order_num).ToList();
            // 递归处理子部门
            foreach (var child in children)
            {
                AttachChildren(child, lookup);
            }
        }

        /// <summary>
        /// 将部门列表转换为前端需要的树形匿名对象
        /// </summary>
        private List<object> ConvertToTreeNodes(List<SysDept> depts)
        {
            var result = new List<object>();
            foreach (var dept in depts)
            {
                result.Add(new
                {
                    dept.id,
                    dept.parent_id,
                    dept.dept_name,
                    dept.order_num,
                    dept.leader,
                    dept.phone,
                    dept.email,
                    dept.status,
                    dept.remark,
                    children = GetChildren(dept.id, depts)
                });
            }
            return result;
        }

        /// <summary>
        /// 获取指定部门的子部门
        /// </summary>
        private List<object> GetChildren(long parentId, List<SysDept> allDepts)
        {
            var children = allDepts.Where(d => d.parent_id == parentId).OrderBy(d => d.order_num).ToList();
            var result = new List<object>();
            foreach (var child in children)
            {
                result.Add(new
                {
                    child.id,
                    child.parent_id,
                    child.dept_name,
                    child.order_num,
                    child.leader,
                    child.phone,
                    child.email,
                    child.status,
                    child.remark,
                    children = GetChildren(child.id, allDepts)
                });
            }
            return result;
        }
    }
}
