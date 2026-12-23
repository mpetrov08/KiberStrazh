using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KiberStrazh.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDetailedTelemetryStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AvailableDiskSpace",
                table: "TelemetryRecords",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "Available disk space in bytes");

            migrationBuilder.AddColumn<long>(
                name: "AvailableRam",
                table: "TelemetryRecords",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "Available RAM in bytes");

            migrationBuilder.AddColumn<int>(
                name: "LogicalProcessorCount",
                table: "TelemetryRecords",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Number of logical processors");

            migrationBuilder.AddColumn<long>(
                name: "TotalDiskSpace",
                table: "TelemetryRecords",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "Total disk space in bytes");

            migrationBuilder.AddColumn<long>(
                name: "TotalRam",
                table: "TelemetryRecords",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "Total RAM in bytes");

            migrationBuilder.AddColumn<long>(
                name: "UsedRam",
                table: "TelemetryRecords",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "Used RAM in bytes");

            migrationBuilder.CreateTable(
                name: "NetworkTelemetryRecords",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the network telemetry record"),
                    TelemetryRecordId = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the telemetry record"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Network interface name"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "Network interface description"),
                    NetworkType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Network type"),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Network interface status"),
                    BytesReceived = table.Column<long>(type: "bigint", nullable: false, comment: "Bytes received"),
                    BytesSent = table.Column<long>(type: "bigint", nullable: false, comment: "Bytes sent")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NetworkTelemetryRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NetworkTelemetryRecords_TelemetryRecords_TelemetryRecordId",
                        column: x => x.TelemetryRecordId,
                        principalTable: "TelemetryRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProcessSnapshots",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the process snapshot"),
                    TelemetryRecordId = table.Column<string>(type: "nvarchar(450)", nullable: false, comment: "Id of the telemetry record"),
                    ProcessId = table.Column<int>(type: "int", nullable: false, comment: "Process ID"),
                    ProcessName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false, comment: "Process name"),
                    MemoryUsage = table.Column<long>(type: "bigint", nullable: false, comment: "Memory usage in bytes")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessSnapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessSnapshots_TelemetryRecords_TelemetryRecordId",
                        column: x => x.TelemetryRecordId,
                        principalTable: "TelemetryRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NetworkTelemetryRecords_TelemetryRecordId",
                table: "NetworkTelemetryRecords",
                column: "TelemetryRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessSnapshots_TelemetryRecordId",
                table: "ProcessSnapshots",
                column: "TelemetryRecordId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NetworkTelemetryRecords");

            migrationBuilder.DropTable(
                name: "ProcessSnapshots");

            migrationBuilder.DropColumn(
                name: "AvailableDiskSpace",
                table: "TelemetryRecords");

            migrationBuilder.DropColumn(
                name: "AvailableRam",
                table: "TelemetryRecords");

            migrationBuilder.DropColumn(
                name: "LogicalProcessorCount",
                table: "TelemetryRecords");

            migrationBuilder.DropColumn(
                name: "TotalDiskSpace",
                table: "TelemetryRecords");

            migrationBuilder.DropColumn(
                name: "TotalRam",
                table: "TelemetryRecords");

            migrationBuilder.DropColumn(
                name: "UsedRam",
                table: "TelemetryRecords");
        }
    }
}
