using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThirdNet.AdminService.Database.DbContext;
using ThirdNet.AdminService.Database.Models;
using ThirdNet.AdminService.DTOs.System;

namespace ThirdNet.AdminService.Services
{
    /// <summary>
    /// 操作日志服务：提供操作日志的分页查询、批量删除和清空功能
    /// </summary>
    public class SysOperLogService
    {
        private readonly IDbContextFactory<AdminDbContext> _dbFactory;

        /// <summary>
        /// 初始化操作日志服务
        /// </summary>
        /// <param name="dbFactory">数据库上下文工厂</param>
        public SysOperLogService(IDbContextFactory<AdminDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        /// <summary>
        /// 分页查询操作日志列表
        /// </summary>
        /// <param name="query">查询条件（支持 title 模糊、business_type 筛选、user_name 模糊、status 筛选）</param>
        /// <returns>分页结果</returns>
        public async Task<object> GetList(OperLogQueryDto query)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var q = db.SysOperLogs.AsNoTracking().AsQueryable();

            // title 模糊查询
            if (!string.IsNullOrWhiteSpace(query.title))
            {
                q = q.Where(x => x.title.Contains(query.title));
            }

            // business_type 筛选
            if (query.business_type.HasValue)
            {
                q = q.Where(x => x.business_type == query.business_type.Value);
            }

            // user_name 模糊查询
            if (!string.IsNullOrWhiteSpace(query.user_name))
            {
                q = q.Where(x => x.user_name.Contains(query.user_name));
            }

            // status 筛选
            if (query.status.HasValue)
            {
                q = q.Where(x => x.status == query.status.Value);
            }

            var total = await q.CountAsync();
            var list = await q
                .OrderByDescending(x => x.oper_time)
                .Skip((query.page_index - 1) * query.page_size)
                .Take(query.page_size)
                .ToListAsync();

            return new
            {
                total,
                list
            };
        }

        /// <summary>
        /// 批量删除操作日志
        /// </summary>
        /// <param name="ids">逗号分隔的日志ID字符串，如 "1,2,3"</param>
        public async Task Delete(string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
            {
                return;
            }

            // 解析为 long 数组
            var idArray = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => long.TryParse(s.Trim(), out var id) ? id : (long?)null)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .ToArray();

            if (idArray.Length == 0)
            {
                return;
            }

            await using var db = await _dbFactory.CreateDbContextAsync();

            var entities = await db.SysOperLogs
                .Where(x => idArray.Contains(x.id))
                .ToListAsync();

            if (entities.Count > 0)
            {
                db.SysOperLogs.RemoveRange(entities);
                await db.SaveChangesAsync();
            }
        }

        /// <summary>
        /// 清空所有操作日志
        /// </summary>
        public async Task Clean()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            // 执行原生 SQL 清空操作日志表
            await db.Database.ExecuteSqlRawAsync("DELETE FROM sys_oper_log");
        }
    }
}
