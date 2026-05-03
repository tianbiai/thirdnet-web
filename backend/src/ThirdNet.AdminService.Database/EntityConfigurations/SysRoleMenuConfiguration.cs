using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 角色-菜单关联表 Fluent API 配置
    /// </summary>
    public class SysRoleMenuConfiguration : IEntityTypeConfiguration<SysRoleMenu>
    {
        public void Configure(EntityTypeBuilder<SysRoleMenu> builder)
        {
            // 表名
            builder.ToTable("sys_role_menu");

            // 主键
            builder.HasKey(x => x.id);

            // 复合唯一约束：防止重复关联
            builder.HasIndex(x => new { x.role_id, x.menu_id }).IsUnique();

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.role_id).HasComment("角色ID");
            builder.Property(x => x.menu_id).HasComment("菜单ID");
        }
    }
}
