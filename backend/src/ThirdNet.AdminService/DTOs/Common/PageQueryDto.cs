namespace ThirdNet.AdminService.DTOs.Common
{
    /// <summary>
    /// 分页查询基类
    /// </summary>
    public class PageQueryDto
    {
        /// <summary>
        /// 页码（从1开始）
        /// </summary>
        public int page_index { get; set; } = 1;

        /// <summary>
        /// 每页条数
        /// </summary>
        public int page_size { get; set; } = 20;
    }
}
