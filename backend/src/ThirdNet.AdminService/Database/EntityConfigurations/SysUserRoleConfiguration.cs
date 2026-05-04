using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 用户-角色关联表 Fluent API 配置
    /// </summary>
    public class SysUserRoleConfiguration : IEntityTypeConfiguration<SysUserRole>
    {
        public void Configure(EntityTypeBuilder<SysUserRole> builder)
        {
            // 表名
            builder.ToTable("sys_user_role");

            // 主键
            builder.HasKey(x => x.id);

            // 复合唯一约束：防止重复关联
            builder.HasIndex(x => new { x.user_id, x.role_id }).IsUnique();

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.user_id).HasComment("用户ID");
            builder.Property(x => x.role_id).HasComment("角色ID");
        }
    }
}
