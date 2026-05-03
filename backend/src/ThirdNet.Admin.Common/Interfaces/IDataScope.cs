namespace ThirdNet.Admin.Common.Interfaces
{
    /// <summary>
    /// 数据范围过滤接口（提供 DeptId、CreatedBy 字段）
    /// </summary>
    public interface IDataScope
    {
        /// <summary>
        /// 部门ID
        /// </summary>
        long DeptId { get; }

        /// <summary>
        /// 创建人
        /// </summary>
        long CreatedBy { get; }
    }
}
