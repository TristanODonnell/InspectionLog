using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InspectionLog.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Location = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    LastInspected = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: true),
                    Summary = table.Column<string>(type: "TEXT", nullable: true),
                    SummarizedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "Id", "LastInspected", "Location", "Name", "Notes", "Status", "SummarizedAt", "Summary", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Golden, CO", "Clear Creek Bridge", "Minor spalling on the north abutment. Expansion joint debris cleared.", null, null, null, "Bridge" },
                    { 2, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aurora, CO", "Pump Station 4", "Pump B vibration up 40% since last visit. Seal is weeping. Pump A normal.", null, null, null, "Pump" },
                    { 3, new DateTime(2026, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lakewood, CO", "Lakewood Substation", "Transformer oil temperature normal. Fence intact. No issues found.", null, null, null, "Substation" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Assets");
        }
    }
}
