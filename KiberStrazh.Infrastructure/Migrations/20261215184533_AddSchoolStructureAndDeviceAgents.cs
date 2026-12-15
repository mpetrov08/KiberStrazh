using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KiberStrazh.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSchoolStructureAndDeviceAgents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Schools_SchoolId",
                table: "Rooms");

            migrationBuilder.DropForeignKey(
                name: "FK_TelemetryRecords_Devices_DeviceId",
                table: "TelemetryRecords");

            migrationBuilder.DropIndex(
                name: "IX_TelemetryRecords_DeviceId",
                table: "TelemetryRecords");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_SchoolId_Name",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "DeviceId",
                table: "TelemetryRecords");

            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "Rooms");

            migrationBuilder.AddColumn<string>(
                name: "DeviceAgentId",
                table: "TelemetryRecords",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                comment: "Id of the agent");

            migrationBuilder.AddColumn<string>(
                name: "FloorId",
                table: "Rooms",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                comment: "Id of the floor, where the room is");

            migrationBuilder.CreateTable(
                name: "Buildings",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the School Building"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Name of the Building"),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the School")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buildings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Buildings_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeviceAgents",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the DeviceAgent"),
                    DeviceId = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the device"),
                    InstalledAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "When the agent is installed"),
                    LastSeenAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Tha last time when the agent was active"),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "When the installation was revoked"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "Is the agent active")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceAgents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceAgents_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Floors",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the Floor"),
                    FloorNumber = table.Column<int>(type: "int", nullable: false, comment: "Nuber of the floor"),
                    BuildingId = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the Building where the floor is")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Floors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Floors_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TelemetryRecords_DeviceAgentId",
                table: "TelemetryRecords",
                column: "DeviceAgentId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_FloorId_Name",
                table: "Rooms",
                columns: new[] { "FloorId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Buildings_SchoolId",
                table: "Buildings",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceAgents_DeviceId",
                table: "DeviceAgents",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Floors_BuildingId",
                table: "Floors",
                column: "BuildingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Floors_FloorId",
                table: "Rooms",
                column: "FloorId",
                principalTable: "Floors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TelemetryRecords_DeviceAgents_DeviceAgentId",
                table: "TelemetryRecords",
                column: "DeviceAgentId",
                principalTable: "DeviceAgents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Floors_FloorId",
                table: "Rooms");

            migrationBuilder.DropForeignKey(
                name: "FK_TelemetryRecords_DeviceAgents_DeviceAgentId",
                table: "TelemetryRecords");

            migrationBuilder.DropTable(
                name: "DeviceAgents");

            migrationBuilder.DropTable(
                name: "Floors");

            migrationBuilder.DropTable(
                name: "Buildings");

            migrationBuilder.DropIndex(
                name: "IX_TelemetryRecords_DeviceAgentId",
                table: "TelemetryRecords");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_FloorId_Name",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "DeviceAgentId",
                table: "TelemetryRecords");

            migrationBuilder.DropColumn(
                name: "FloorId",
                table: "Rooms");

            migrationBuilder.AddColumn<string>(
                name: "DeviceId",
                table: "TelemetryRecords",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                comment: "Id of the device");

            migrationBuilder.AddColumn<string>(
                name: "SchoolId",
                table: "Rooms",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                comment: "Id of the school, where the room is");

            migrationBuilder.CreateIndex(
                name: "IX_TelemetryRecords_DeviceId",
                table: "TelemetryRecords",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_SchoolId_Name",
                table: "Rooms",
                columns: new[] { "SchoolId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Schools_SchoolId",
                table: "Rooms",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TelemetryRecords_Devices_DeviceId",
                table: "TelemetryRecords",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
