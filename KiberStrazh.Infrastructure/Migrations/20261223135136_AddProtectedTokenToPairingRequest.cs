using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KiberStrazh.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProtectedTokenToPairingRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProtectedToken",
                table: "PairingRequests",
                type: "nvarchar(max)",
                nullable: true,
                comment: "Protected agent token waiting for delivery");

            migrationBuilder.AddColumn<DateTime>(
                name: "TokenDeliveredAt",
                table: "PairingRequests",
                type: "datetime2",
                nullable: true,
                comment: "When the agent receives its token");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProtectedToken",
                table: "PairingRequests");

            migrationBuilder.DropColumn(
                name: "TokenDeliveredAt",
                table: "PairingRequests");
        }
    }
}
