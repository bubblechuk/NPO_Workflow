using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NPO_Workflow.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleDisplayName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "Roles",
                type: "text",
                nullable: false,
                defaultValue: "");
            migrationBuilder.Sql("""
                                 UPDATE "Roles"
                                 SET "DisplayName" = CASE "Name"
                                     WHEN 'admin' THEN 'Администратор'
                                     WHEN 'technologist' THEN 'Технолог'
                                     WHEN 'estimator' THEN 'Нормировщик',
                                     WHEN 'director' THEN 'Директор'
                                     ELSE "Name"
                                 END;
                                 """);
        }
        

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "Roles");
        }
    }
}
