using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 系统菜单表 Fluent API 配置
    /// </summary>
    public class SysMenuConfiguration : IEntityTypeConfiguration<SysMenu>
    {
        public void Configure(EntityTypeBuilder<SysMenu> builder)
        {
            // 表名
            builder.ToTable("sys_menu");

            // 主键
            builder.HasKey(x => x.id);

            // 唯一约束：权限标识
            builder.HasIndex(x => x.permission).IsUnique();

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.parent_id).HasDefaultValue(0).HasComment("父菜单ID（0=顶级）");
            builder.Property(x => x.menu_name).IsRequired().HasComment("菜单名称");
            builder.Property(x => x.menu_type).IsRequired().HasComment("菜单类型（M=目录 C=菜单 F=按钮）");
            builder.Property(x => x.path).HasComment("路由地址");
            builder.Property(x => x.component).HasComment("组件路径");
            builder.Property(x => x.permission).HasComment("权限标识");
            builder.Property(x => x.icon).HasComment("图标");
            builder.Property(x => x.order_num).HasDefaultValue(0).HasComment("排序");
            builder.Property(x => x.visible).HasDefaultValue(0).HasComment("是否可见（0=显示 1=隐藏）");
            builder.Property(x => x.status).HasDefaultValue(0).HasComment("状态（0=正常 1=禁用）");
            builder.Property(x => x.created_by).HasComment("创建人");
            builder.Property(x => x.created_time).HasDefaultValueSql("now()").HasComment("创建时间");
            builder.Property(x => x.updated_by).HasComment("更新人");
            builder.Property(x => x.updated_time).HasComment("更新时间");
            builder.Property(x => x.remark).HasComment("备注");
        }
    }
}
