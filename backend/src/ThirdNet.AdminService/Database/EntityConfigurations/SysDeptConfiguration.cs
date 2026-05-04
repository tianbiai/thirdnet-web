using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 系统部门表 Fluent API 配置
    /// </summary>
    public class SysDeptConfiguration : IEntityTypeConfiguration<SysDept>
    {
        public void Configure(EntityTypeBuilder<SysDept> builder)
        {
            // 表名
            builder.ToTable("sys_dept");

            // 主键
            builder.HasKey(x => x.id);

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.parent_id).HasDefaultValue(0).HasComment("父部门ID（0=顶级）");
            builder.Property(x => x.dept_name).IsRequired().HasComment("部门名称");
            builder.Property(x => x.order_num).HasDefaultValue(0).HasComment("排序");
            builder.Property(x => x.leader).HasComment("负责人");
            builder.Property(x => x.phone).HasComment("联系电话");
            builder.Property(x => x.email).HasComment("邮箱");
            builder.Property(x => x.status).HasDefaultValue(0).HasComment("状态（0=正常 1=禁用）");
            builder.Property(x => x.created_by).HasComment("创建人");
            builder.Property(x => x.created_time).HasDefaultValueSql("now()").HasComment("创建时间");
            builder.Property(x => x.updated_by).HasComment("更新人");
            builder.Property(x => x.updated_time).HasComment("更新时间");
            builder.Property(x => x.remark).HasComment("备注");
        }
    }
}
