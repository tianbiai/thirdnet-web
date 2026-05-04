using Microsoft.EntityFrameworkCore;
using ThirdNet.AdminService.Database.Models;

namespace ThirdNet.AdminService.Database.DbContext
{
    /// <summary>
    /// 管理后台数据库上下文（独立 DbContext，管理所有 sys_* 前缀的表）
    /// </summary>
    public class AdminDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options) { }

        /// <summary>
        /// 用户表
        /// </summary>
        public DbSet<SysUser> SysUsers { get; set; }

        /// <summary>
        /// 角色表
        /// </summary>
        public DbSet<SysRole> SysRoles { get; set; }

        /// <summary>
        /// 菜单表
        /// </summary>
        public DbSet<SysMenu> SysMenus { get; set; }

        /// <summary>
        /// 部门表
        /// </summary>
        public DbSet<SysDept> SysDepts { get; set; }

        /// <summary>
        /// 字典类型表
        /// </summary>
        public DbSet<SysDictType> SysDictTypes { get; set; }

        /// <summary>
        /// 字典数据表
        /// </summary>
        public DbSet<SysDictData> SysDictDatas { get; set; }

        /// <summary>
        /// 操作日志表
        /// </summary>
        public DbSet<SysOperLog> SysOperLogs { get; set; }

        /// <summary>
        /// 用户-角色关联表
        /// </summary>
        public DbSet<SysUserRole> SysUserRoles { get; set; }

        /// <summary>
        /// 角色-菜单关联表
        /// </summary>
        public DbSet<SysRoleMenu> SysRoleMenus { get; set; }

        /// <summary>
        /// 角色-部门关联表
        /// </summary>
        public DbSet<SysRoleDept> SysRoleDepts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AdminDbContext).Assembly);
        }
    }
}
