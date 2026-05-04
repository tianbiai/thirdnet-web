using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ThirdNet.AdminService.Database.DbContext
{
    /// <summary>
    /// EF Core 设计时数据库上下文工厂（用于生成迁移，不依赖 Startup.cs）
    /// </summary>
    public class AdminDesignTimeDbContextFactory : IDesignTimeDbContextFactory<AdminDbContext>
    {
        public AdminDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=thirdnet_admin;Username=postgres;Password=postgres");
            return new AdminDbContext(optionsBuilder.Options);
        }
    }
}
