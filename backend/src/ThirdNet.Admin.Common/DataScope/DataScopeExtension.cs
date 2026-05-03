using System.Collections.Generic;
using System.Linq;
using ThirdNet.Admin.Common.Enums;
using ThirdNet.Admin.Common.Interfaces;
using DataScopeEnum = ThirdNet.Admin.Common.Enums.DataScope;

namespace ThirdNet.Admin.Common.DataScope
{
    /// <summary>
    /// 数据范围过滤扩展方法
    /// </summary>
    public static class DataScopeExtension
    {
        /// <summary>
        /// 对查询应用数据范围过滤
        /// </summary>
        /// <typeparam name="T">实现了 IDataScope 接口的实体类型</typeparam>
        /// <param name="query">原始查询</param>
        /// <param name="userId">当前用户ID</param>
        /// <param name="deptId">当前用户部门ID</param>
        /// <param name="dataScope">数据范围类型</param>
        /// <param name="customDeptIds">自定义数据范围的部门ID列表</param>
        /// <param name="allChildDeptIds">所有子部门ID列表（本部门及以下时使用）</param>
        public static IQueryable<T> ApplyDataScope<T>(
            this IQueryable<T> query,
            long userId,
            long deptId,
            DataScopeEnum dataScope,
            List<long>? customDeptIds = null,
            List<long>? allChildDeptIds = null) where T : class, IDataScope
        {
            return dataScope switch
            {
                // 全部数据：无过滤
                DataScopeEnum.All => query,

                // 自定义：从 SysRoleDept 取指定部门 ID 集合
                DataScopeEnum.Custom => customDeptIds != null && customDeptIds.Count > 0
                    ? query.Where(x => customDeptIds.Contains(x.DeptId))
                    : query.Where(x => false),

                // 本部门：DeptId == user.DeptId
                DataScopeEnum.Department => query.Where(x => x.DeptId == deptId),

                // 本部门及以下：DeptId IN (user.DeptId + 递归所有子部门 ID)
                DataScopeEnum.DepartmentAndBelow => allChildDeptIds != null && allChildDeptIds.Count > 0
                    ? query.Where(x => allChildDeptIds.Contains(x.DeptId))
                    : query.Where(x => x.DeptId == deptId),

                // 仅本人：CreatedBy == user.Id
                DataScopeEnum.Self => query.Where(x => x.CreatedBy == userId),

                _ => query
            };
        }
    }
}
