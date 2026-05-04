using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.AdminService
{
    /// <summary>
    /// 数据库初始化辅助类
    /// </summary>
    public static class MigrateHelper
    {
        /// <summary>
        /// 初始化 ThirdNet 框架数据库和管理后台数据库
        /// </summary>
        public static void InitializeDatabases(this IApplicationBuilder app)
        {
            // 初始化 ThirdNetDbContext（框架数据库）
            using (var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var frameworkDb = scope.ServiceProvider.GetRequiredService<ThirdNetDbContext>();
                frameworkDb.Database.Migrate();

                // 注册 AdminService 应用（client_id: admin）
                SeedData.EnsureApplicationInfo(frameworkDb);
            }

            // 初始化 AdminDbContext（管理后台数据库）
            using (var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var adminDb = scope.ServiceProvider.GetRequiredService<Database.DbContext.AdminDbContext>();
                adminDb.Database.Migrate();

                // 初始化管理后台种子数据
                SeedData.EnsureAdminSeedData(adminDb).GetAwaiter().GetResult();
            }
        }
    }
}
