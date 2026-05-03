namespace ThirdNet.AdminService.DTOs.System
{
    /// <summary>
    /// 新增菜单
    /// </summary>
    public class MenuCreateDto
    {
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
        /// 路由地址
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 组件路径
        /// </summary>
        public string component { get; set; }

        /// <summary>
        /// 权限标识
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
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }

    /// <summary>
    /// 修改菜单
    /// </summary>
    public class MenuUpdateDto
    {
        /// <summary>
        /// 菜单ID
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
        /// 路由地址
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 组件路径
        /// </summary>
        public string component { get; set; }

        /// <summary>
        /// 权限标识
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
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }
}
