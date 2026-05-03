using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Reflection;
using ThirdNet.Core.AspNetCore;
using ThirdNet.Core.Common;
using Asp.Versioning.ApiExplorer;
using ThirdNet.AdminService.Services;

namespace ThirdNet.AdminService
{
    /// <summary>
    /// 启动配置类
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// 配置信息接口
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// 构造函数，加载配置信息
        /// </summary>
        public Startup(IConfiguration config)
        {
            Configuration = config;
        }

        /// <summary>
        /// 配置依赖
        /// </summary>
        public void ConfigureServices(IServiceCollection services)
        {
            var assembly = typeof(Startup).GetTypeInfo().Assembly.GetName().Name;

            // 配置 ThirdNetDbContext 数据库（框架数据库）
            services.AddInitDbWithPostgresql(assembly, Configuration["DefaultConnectionString"].GetConnectionStringWithAppName());

            // 配置 AdminDbContext（管理后台数据库，独立 DbContext）
            services.AddDbContext<AdminService.Database.DbContext.AdminDbContext>(options =>
            {
                var connectionString = Configuration["DefaultConnectionString"];
                options.UseNpgsql(connectionString);
            });

            // 启用压缩
            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
            });

            // 配置限流
            services.AddThirdNetIpAndApplicationPathRateLimiting(Configuration);

            // 配置 JWT 认证
            services.AddThirdNetDefaultRSAJwt(Configuration);

            // 配置 Redis
            services.AddRedisExtensionService(Configuration);

            // 配置 ThirdNet MVC（含框架 Auth、JsonLowercasePolicy）
            services.AddThirdNetMvcWithPostgresql(Configuration);

            // 覆盖 JSON 命名策略为 snake_case（管理后台专用）
            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy =
                    new Admin.Common.Extensions.SnakeCaseNamingPolicy();
            });

            // 注册账号验证器
            services.AddScoped<IAccountValidator, Auth.AdminAccountValidator>();

            // 注册缓存层（RedisHandler + CacheManager 实现 ICacheReader/ICacheRefresh）
            services.AddScoped<Admin.Cache.RedisHandler>();
            services.AddScoped<Admin.Cache.Interfaces.ICacheReader, Admin.Cache.CacheManager>();
            services.AddScoped<Admin.Cache.Interfaces.ICacheRefresh, Admin.Cache.CacheManager>();

            // 注册权限过滤器和操作日志过滤器
            services.AddScoped<Auth.AdminPermissionFilter>();
            services.AddScoped<Filters.OperLogFilter>();

            // 注册业务 Service
            services.AddScoped<AuthService>();
            services.AddScoped<SysUserService>();
            services.AddScoped<SysRoleService>();
            services.AddScoped<SysMenuService>();
            services.AddScoped<SysDeptService>();
            services.AddScoped<SysDictTypeService>();
            services.AddScoped<SysDictDataService>();
            services.AddScoped<SysOperLogService>();
            services.AddScoped<CommonService>();

            // 配置帮助页面
            services.Configure<HelpPageOptions>(Configuration.GetSection("HelpPage"));
            services.AddThirdNetVersioningHelpPage(Configuration.GetSection("HelpPage").Get<HelpPageOptions>());
            services.AddControllers();
        }

        /// <summary>
        /// 配置应用
        /// </summary>
        public void Configure(IApplicationBuilder app, ILoggerFactory loggerFactory,
                                    IApiVersionDescriptionProvider provider, IOptions<HelpPageOptions> options)
        {
            // 初始化框架数据库和管理后台数据库
            app.InitializeDatabases();

            // 配置对象映射
            Map.MapHelper.ConfigMapper();

            // 启用压缩
            app.UseResponseCompression();
            app.UseStaticFiles();

            // 启用帮助页面
            app.UseThirdNetVersioningHelpPage(provider, options.Value);

            // 启用 MVC 中间件管道
            app.UseThirdNetMvc(loggerFactory);
        }
    }
}
