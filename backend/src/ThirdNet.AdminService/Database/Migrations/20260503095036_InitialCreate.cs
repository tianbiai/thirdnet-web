using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ThirdNet.AdminService.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_dept",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    parent_id = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L, comment: "父部门ID（0=顶级）"),
                    dept_name = table.Column<string>(type: "text", nullable: false, comment: "部门名称"),
                    order_num = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "排序"),
                    leader = table.Column<string>(type: "text", nullable: true, comment: "负责人"),
                    phone = table.Column<string>(type: "text", nullable: true, comment: "联系电话"),
                    email = table.Column<string>(type: "text", nullable: true, comment: "邮箱"),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "状态（0=正常 1=禁用）"),
                    created_by = table.Column<long>(type: "bigint", nullable: false, comment: "创建人"),
                    created_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()", comment: "创建时间"),
                    updated_by = table.Column<long>(type: "bigint", nullable: true, comment: "更新人"),
                    updated_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "更新时间"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "备注")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_dept", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_dict_type",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dict_name = table.Column<string>(type: "text", nullable: false, comment: "字典名称"),
                    dict_type = table.Column<string>(type: "text", nullable: false, comment: "字典类型标识"),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "状态（0=正常 1=停用）"),
                    created_by = table.Column<long>(type: "bigint", nullable: false, comment: "创建人"),
                    created_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()", comment: "创建时间"),
                    updated_by = table.Column<long>(type: "bigint", nullable: true, comment: "更新人"),
                    updated_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "更新时间"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "备注")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_dict_type", x => x.id);
                    table.UniqueConstraint("AK_sys_dict_type_dict_type", x => x.dict_type);
                });

            migrationBuilder.CreateTable(
                name: "sys_menu",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    parent_id = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L, comment: "父菜单ID（0=顶级）"),
                    menu_name = table.Column<string>(type: "text", nullable: false, comment: "菜单名称"),
                    menu_type = table.Column<string>(type: "text", nullable: false, comment: "菜单类型（M=目录 C=菜单 F=按钮）"),
                    path = table.Column<string>(type: "text", nullable: true, comment: "路由地址"),
                    component = table.Column<string>(type: "text", nullable: true, comment: "组件路径"),
                    permission = table.Column<string>(type: "text", nullable: true, comment: "权限标识"),
                    icon = table.Column<string>(type: "text", nullable: true, comment: "图标"),
                    order_num = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "排序"),
                    visible = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "是否可见（0=显示 1=隐藏）"),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "状态（0=正常 1=禁用）"),
                    created_by = table.Column<long>(type: "bigint", nullable: false, comment: "创建人"),
                    created_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()", comment: "创建时间"),
                    updated_by = table.Column<long>(type: "bigint", nullable: true, comment: "更新人"),
                    updated_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "更新时间"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "备注")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_menu", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_oper_log",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "text", nullable: true, comment: "操作模块"),
                    business_type = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "操作类型（0=其它 1=新增 2=修改 3=删除 4=导出）"),
                    method = table.Column<string>(type: "text", nullable: true, comment: "请求方法"),
                    request_url = table.Column<string>(type: "text", nullable: true, comment: "请求URL"),
                    request_method = table.Column<string>(type: "text", nullable: true, comment: "HTTP方法"),
                    request_param = table.Column<string>(type: "text", nullable: true, comment: "请求参数"),
                    response_result = table.Column<string>(type: "text", nullable: true, comment: "响应结果"),
                    user_id = table.Column<long>(type: "bigint", nullable: true, comment: "操作人ID"),
                    user_name = table.Column<string>(type: "text", nullable: true, comment: "操作人用户名"),
                    oper_ip = table.Column<string>(type: "text", nullable: true, comment: "操作IP"),
                    oper_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()", comment: "操作时间"),
                    cost_time = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L, comment: "耗时（毫秒）"),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "状态（0=正常 1=异常）"),
                    error_msg = table.Column<string>(type: "text", nullable: true, comment: "错误消息")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_oper_log", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_role",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    role_name = table.Column<string>(type: "text", nullable: false, comment: "角色名称"),
                    role_key = table.Column<string>(type: "text", nullable: false, comment: "角色标识"),
                    role_sort = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "排序"),
                    data_scope = table.Column<int>(type: "integer", nullable: false, defaultValue: 1, comment: "数据范围（1=全部 2=自定义 3=本部门 4=本部门及以下 5=仅本人）"),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "状态（0=正常 1=禁用）"),
                    created_by = table.Column<long>(type: "bigint", nullable: false, comment: "创建人"),
                    created_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()", comment: "创建时间"),
                    updated_by = table.Column<long>(type: "bigint", nullable: true, comment: "更新人"),
                    updated_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "更新时间"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "备注")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_role", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_role_dept",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    role_id = table.Column<long>(type: "bigint", nullable: false, comment: "角色ID"),
                    dept_id = table.Column<long>(type: "bigint", nullable: false, comment: "部门ID")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_role_dept", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_role_menu",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    role_id = table.Column<long>(type: "bigint", nullable: false, comment: "角色ID"),
                    menu_id = table.Column<long>(type: "bigint", nullable: false, comment: "菜单ID")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_role_menu", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_user",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_name = table.Column<string>(type: "text", nullable: false, comment: "用户名（登录名）"),
                    password_hash = table.Column<string>(type: "text", nullable: false, comment: "密码哈希"),
                    salt = table.Column<string>(type: "text", nullable: false, comment: "密码盐值"),
                    nick_name = table.Column<string>(type: "text", nullable: false, comment: "昵称"),
                    email = table.Column<string>(type: "text", nullable: true, comment: "邮箱"),
                    phone = table.Column<string>(type: "text", nullable: true, comment: "手机号"),
                    avatar = table.Column<string>(type: "text", nullable: true, comment: "头像路径"),
                    dept_id = table.Column<long>(type: "bigint", nullable: false, comment: "所属部门ID"),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "状态（0=正常 1=禁用）"),
                    login_ip = table.Column<string>(type: "text", nullable: true, comment: "最后登录IP"),
                    login_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "最后登录时间"),
                    created_by = table.Column<long>(type: "bigint", nullable: false, comment: "创建人"),
                    created_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()", comment: "创建时间"),
                    updated_by = table.Column<long>(type: "bigint", nullable: true, comment: "更新人"),
                    updated_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "更新时间"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "备注")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_user", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_user_role",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: false, comment: "用户ID"),
                    role_id = table.Column<long>(type: "bigint", nullable: false, comment: "角色ID")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_user_role", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sys_dict_data",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false, comment: "主键")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dict_type = table.Column<string>(type: "text", nullable: false, comment: "字典类型标识"),
                    dict_label = table.Column<string>(type: "text", nullable: false, comment: "字典标签"),
                    dict_value = table.Column<string>(type: "text", nullable: false, comment: "字典值"),
                    dict_sort = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "排序"),
                    css_class = table.Column<string>(type: "text", nullable: true, comment: "样式属性"),
                    status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0, comment: "状态（0=正常 1=停用）"),
                    created_by = table.Column<long>(type: "bigint", nullable: false, comment: "创建人"),
                    created_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()", comment: "创建时间"),
                    updated_by = table.Column<long>(type: "bigint", nullable: true, comment: "更新人"),
                    updated_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "更新时间"),
                    remark = table.Column<string>(type: "text", nullable: true, comment: "备注")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_dict_data", x => x.id);
                    table.ForeignKey(
                        name: "FK_sys_dict_data_sys_dict_type_dict_type",
                        column: x => x.dict_type,
                        principalTable: "sys_dict_type",
                        principalColumn: "dict_type",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sys_dict_data_dict_type",
                table: "sys_dict_data",
                column: "dict_type");

            migrationBuilder.CreateIndex(
                name: "IX_sys_dict_type_dict_type",
                table: "sys_dict_type",
                column: "dict_type",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_menu_permission",
                table: "sys_menu",
                column: "permission",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_oper_log_time",
                table: "sys_oper_log",
                column: "oper_time");

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_role_key",
                table: "sys_role",
                column: "role_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_dept_role_id_dept_id",
                table: "sys_role_dept",
                columns: new[] { "role_id", "dept_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_role_menu_role_id_menu_id",
                table: "sys_role_menu",
                columns: new[] { "role_id", "menu_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_user_name",
                table: "sys_user",
                column: "user_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_user_role_user_id_role_id",
                table: "sys_user_role",
                columns: new[] { "user_id", "role_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_dept");

            migrationBuilder.DropTable(
                name: "sys_dict_data");

            migrationBuilder.DropTable(
                name: "sys_menu");

            migrationBuilder.DropTable(
                name: "sys_oper_log");

            migrationBuilder.DropTable(
                name: "sys_role");

            migrationBuilder.DropTable(
                name: "sys_role_dept");

            migrationBuilder.DropTable(
                name: "sys_role_menu");

            migrationBuilder.DropTable(
                name: "sys_user");

            migrationBuilder.DropTable(
                name: "sys_user_role");

            migrationBuilder.DropTable(
                name: "sys_dict_type");
        }
    }
}
