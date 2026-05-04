namespace ThirdNet.Admin.Common.Enums
{
    /// <summary>
    /// 数据范围枚举
    /// </summary>
    public enum DataScope
    {
        /// <summary>
        /// 全部数据
        /// </summary>
        All = 1,

        /// <summary>
        /// 自定义
        /// </summary>
        Custom = 2,

        /// <summary>
        /// 本部门
        /// </summary>
        Department = 3,

        /// <summary>
        /// 本部门及以下
        /// </summary>
        DepartmentAndBelow = 4,

        /// <summary>
        /// 仅本人
        /// </summary>
        Self = 5
    }
}
