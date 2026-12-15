using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KiberStrazh.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEnums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Severity",
                table: "Alerts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Severity of the alarm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Severity",
                table: "Alerts");
        }
    }
}
