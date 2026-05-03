using System.Collections.Generic;
using ThirdNet.AdminService.DTOs.Common;

namespace ThirdNet.AdminService.DTOs.System
{
    /// <summary>
    /// 角色查询条件
    /// </summary>
    public class RoleQueryDto : PageQueryDto
    {
        /// <summary>
        /// 角色名称（模糊查询）
        /// </summary>
        public string role_name { get; set; }

        /// <summary>
        /// 角色标识（模糊查询）
        /// </summary>
        public string role_key { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int? status { get; set; }
    }

    /// <summary>
    /// 新增角色
    /// </summary>
    public class RoleCreateDto
    {
        /// <summary>
        /// 角色名称
        /// </summary>
        public string role_name { get; set; }

        /// <summary>
        /// 角色标识
        /// </summary>
        public string role_key { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int role_sort { get; set; }

        /// <summary>
        /// 数据范围（1=全部 2=自定义 3=本部门 4=本部门及以下 5=仅本人）
        /// </summary>
        public int data_scope { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }

    /// <summary>
    /// 修改角色
    /// </summary>
    public class RoleUpdateDto
    {
        /// <summary>
        /// 角色ID
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string role_name { get; set; }

        /// <summary>
        /// 角色标识
        /// </summary>
        public string role_key { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int role_sort { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }

    /// <summary>
    /// 修改数据范围
    /// </summary>
    public class DataScopeDto
    {
        /// <summary>
        /// 角色ID
        /// </summary>
        public long role_id { get; set; }

        /// <summary>
        /// 数据范围（1=全部 2=自定义 3=本部门 4=本部门及以下 5=仅本人）
        /// </summary>
        public int data_scope { get; set; }

        /// <summary>
        /// 自定义部门ID列表（data_scope=2时使用）
        /// </summary>
        public List<long> dept_ids { get; set; }
    }

    /// <summary>
    /// 分配角色菜单权限
    /// </summary>
    public class AssignMenusDto
    {
        /// <summary>
        /// 菜单ID列表
        /// </summary>
        public List<long> menu_ids { get; set; }
    }
}
