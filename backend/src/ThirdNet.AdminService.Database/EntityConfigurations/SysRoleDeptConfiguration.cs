using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 角色-部门关联表 Fluent API 配置
    /// </summary>
    public class SysRoleDeptConfiguration : IEntityTypeConfiguration<SysRoleDept>
    {
        public void Configure(EntityTypeBuilder<SysRoleDept> builder)
        {
            // 表名
            builder.ToTable("sys_role_dept");

            // 主键
            builder.HasKey(x => x.id);

            // 复合唯一约束：防止重复关联
            builder.HasIndex(x => new { x.role_id, x.dept_id }).IsUnique();

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.role_id).HasComment("角色ID");
            builder.Property(x => x.dept_id).HasComment("部门ID");
        }
    }
}
