using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.EntityConfigurations
{
    /// <summary>
    /// 系统用户表 Fluent API 配置
    /// </summary>
    public class SysUserConfiguration : IEntityTypeConfiguration<SysUser>
    {
        public void Configure(EntityTypeBuilder<SysUser> builder)
        {
            // 表名
            builder.ToTable("sys_user");

            // 主键
            builder.HasKey(x => x.id);

            // 唯一约束：用户名
            builder.HasIndex(x => x.user_name).IsUnique();

            // 字段配置
            builder.Property(x => x.id).HasComment("主键");
            builder.Property(x => x.user_name).IsRequired().HasComment("用户名（登录名）");
            builder.Property(x => x.password_hash).IsRequired().HasComment("密码哈希");
            builder.Property(x => x.salt).IsRequired().HasComment("密码盐值");
            builder.Property(x => x.nick_name).IsRequired().HasComment("昵称");
            builder.Property(x => x.email).HasComment("邮箱");
            builder.Property(x => x.phone).HasComment("手机号");
            builder.Property(x => x.avatar).HasComment("头像路径");
            builder.Property(x => x.dept_id).HasComment("所属部门ID");
            builder.Property(x => x.status).HasDefaultValue(0).HasComment("状态（0=正常 1=禁用）");
            builder.Property(x => x.login_ip).HasComment("最后登录IP");
            builder.Property(x => x.login_date).HasComment("最后登录时间");
            builder.Property(x => x.created_by).HasComment("创建人");
            builder.Property(x => x.created_time).HasDefaultValueSql("now()").HasComment("创建时间");
            builder.Property(x => x.updated_by).HasComment("更新人");
            builder.Property(x => x.updated_time).HasComment("更新时间");
            builder.Property(x => x.remark).HasComment("备注");
        }
    }
}
