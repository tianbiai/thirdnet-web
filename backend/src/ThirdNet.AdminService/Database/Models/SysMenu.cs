namespace ThirdNet.AdminService.Database.Models
{
    /// <summary>
    /// 系统菜单实体（树形结构：目录/菜单/按钮三级）
    /// </summary>
    public class SysMenu
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 父菜单ID（0=顶级）
        /// </summary>
        public long parent_id { get; set; }

        /// <summary>
        /// 菜单名称
        /// </summary>
        public string menu_name { get; set; }

        /// <summary>
        /// 菜单类型（M=目录 C=菜单 F=按钮）
        /// </summary>
        public string menu_type { get; set; }

        /// <summary>
        /// 路由地址（前端路由 path）
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 组件路径（前端组件文件路径）
        /// </summary>
        public string component { get; set; }

        /// <summary>
        /// 权限标识（如 sys:user:list）
        /// </summary>
        public string permission { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string icon { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int order_num { get; set; }

        /// <summary>
        /// 是否可见（0=显示 1=隐藏）
        /// </summary>
        public int visible { get; set; }

        /// <summary>
        /// 状态（0=正常 1=禁用）
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public long created_by { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime created_time { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public long? updated_by { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? updated_time { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }
}
