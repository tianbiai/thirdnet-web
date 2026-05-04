using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 字典类型表 Fluent API 配置
    /// </summary>
    public class SysDictTypeConfiguration : IEntityTypeConfiguration<SysDictType>
    {
        public void Configure(EntityTypeBuilder<SysDictType> builder)
        {
            // 表名
            builder.ToTable("sys_dict_type");

            // 主键
            builder.HasKey(x => x.id);

            // 唯一约束：字典类型标识
            builder.HasIndex(x => x.dict_type).IsUnique();

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.dict_name).IsRequired().HasComment("字典名称");
            builder.Property(x => x.dict_type).IsRequired().HasComment("字典类型标识");
            builder.Property(x => x.status).HasDefaultValue(0).HasComment("状态（0=正常 1=停用）");
            builder.Property(x => x.created_by).HasComment("创建人");
            builder.Property(x => x.created_time).HasDefaultValueSql("now()").HasComment("创建时间");
            builder.Property(x => x.updated_by).HasComment("更新人");
            builder.Property(x => x.updated_time).HasComment("更新时间");
            builder.Property(x => x.remark).HasComment("备注");
        }
    }
}
