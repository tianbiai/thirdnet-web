using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 操作日志表 Fluent API 配置
    /// </summary>
    public class SysOperLogConfiguration : IEntityTypeConfiguration<SysOperLog>
    {
        public void Configure(EntityTypeBuilder<SysOperLog> builder)
        {
            // 表名
            builder.ToTable("sys_oper_log");

            // 主键
            builder.HasKey(x => x.id);

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.title).HasComment("操作模块");
            builder.Property(x => x.business_type).HasDefaultValue(0).HasComment("操作类型（0=其它 1=新增 2=修改 3=删除 4=导出）");
            builder.Property(x => x.method).HasComment("请求方法");
            builder.Property(x => x.request_url).HasComment("请求URL");
            builder.Property(x => x.request_method).HasComment("HTTP方法");
            builder.Property(x => x.request_param).HasComment("请求参数");
            builder.Property(x => x.response_result).HasComment("响应结果");
            builder.Property(x => x.user_id).HasComment("操作人ID");
            builder.Property(x => x.user_name).HasComment("操作人用户名");
            builder.Property(x => x.oper_ip).HasComment("操作IP");
            builder.Property(x => x.oper_time).HasDefaultValueSql("now()").HasComment("操作时间");
            builder.Property(x => x.cost_time).HasDefaultValue(0).HasComment("耗时（毫秒）");
            builder.Property(x => x.status).HasDefaultValue(0).HasComment("状态（0=正常 1=异常）");
            builder.Property(x => x.error_msg).HasComment("错误消息");

            // 索引：按操作时间查询
            builder.HasIndex(x => x.oper_time).HasDatabaseName("idx_oper_log_time");
        }
    }
}
