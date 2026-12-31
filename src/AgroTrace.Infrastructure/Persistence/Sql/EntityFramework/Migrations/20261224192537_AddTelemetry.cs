using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddTelemetry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Telemetries",
                schema: "GestionLogistica",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemperatureCelsius = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RelativeHumidity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TimeInfo = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CargoManifestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SensorId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Telemetries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Telemetries_CargoManifests_CargoManifestId",
                        column: x => x.CargoManifestId,
                        principalSchema: "GestionLogistica",
                        principalTable: "CargoManifests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Telemetries_Sensors_SensorId",
                        column: x => x.SensorId,
                        principalSchema: "GestionLogistica",
                        principalTable: "Sensors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Telemetries_CargoManifestId",
                schema: "GestionLogistica",
                table: "Telemetries",
                column: "CargoManifestId");

            migrationBuilder.CreateIndex(
                name: "IX_Telemetries_SensorId",
                schema: "GestionLogistica",
                table: "Telemetries",
                column: "SensorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Telemetries",
                schema: "GestionLogistica");
        }
    }
}
