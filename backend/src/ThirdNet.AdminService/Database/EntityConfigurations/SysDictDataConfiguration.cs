using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 字典数据表 Fluent API 配置
    /// </summary>
    public class SysDictDataConfiguration : IEntityTypeConfiguration<SysDictData>
    {
        public void Configure(EntityTypeBuilder<SysDictData> builder)
        {
            // 表名
            builder.ToTable("sys_dict_data");

            // 主键
            builder.HasKey(x => x.id);

            // 外键：dict_type 引用 sys_dict_type.dict_type（UK 列）
            builder.HasOne<SysDictType>()
                .WithMany()
                .HasForeignKey(x => x.dict_type)
                .HasPrincipalKey(x => x.dict_type)
                .OnDelete(DeleteBehavior.Cascade);

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.dict_type).IsRequired().HasComment("字典类型标识");
            builder.Property(x => x.dict_label).IsRequired().HasComment("字典标签");
            builder.Property(x => x.dict_value).IsRequired().HasComment("字典值");
            builder.Property(x => x.dict_sort).HasDefaultValue(0).HasComment("排序");
            builder.Property(x => x.css_class).HasComment("样式属性");
            builder.Property(x => x.status).HasDefaultValue(0).HasComment("状态（0=正常 1=停用）");
            builder.Property(x => x.created_by).HasComment("创建人");
            builder.Property(x => x.created_time).HasDefaultValueSql("now()").HasComment("创建时间");
            builder.Property(x => x.updated_by).HasComment("更新人");
            builder.Property(x => x.updated_time).HasComment("更新时间");
            builder.Property(x => x.remark).HasComment("备注");
        }
    }
}
