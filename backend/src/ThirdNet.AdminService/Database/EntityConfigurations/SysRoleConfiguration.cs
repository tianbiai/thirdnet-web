using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 系统角色表 Fluent API 配置
    /// </summary>
    public class SysRoleConfiguration : IEntityTypeConfiguration<SysRole>
    {
        public void Configure(EntityTypeBuilder<SysRole> builder)
        {
            // 表名
            builder.ToTable("sys_role");

            // 主键
            builder.HasKey(x => x.id);

            // 唯一约束：角色标识
            builder.HasIndex(x => x.role_key).IsUnique();

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.role_name).IsRequired().HasComment("角色名称");
            builder.Property(x => x.role_key).IsRequired().HasComment("角色标识");
            builder.Property(x => x.role_sort).HasDefaultValue(0).HasComment("排序");
            builder.Property(x => x.data_scope).HasDefaultValue(1).HasComment("数据范围（1=全部 2=自定义 3=本部门 4=本部门及以下 5=仅本人）");
            builder.Property(x => x.status).HasDefaultValue(0).HasComment("状态（0=正常 1=禁用）");
            builder.Property(x => x.created_by).HasComment("创建人");
            builder.Property(x => x.created_time).HasDefaultValueSql("now()").HasComment("创建时间");
            builder.Property(x => x.updated_by).HasComment("更新人");
            builder.Property(x => x.updated_time).HasComment("更新时间");
            builder.Property(x => x.remark).HasComment("备注");
        }
    }
}
