using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class TelemetryAsCargoManifestEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Telemetries_CargoManifests_CargoManifestId",
                schema: "GestionLogistica",
                table: "Telemetries");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAt",
                schema: "GestionLogistica",
                table: "Telemetries",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "GestionLogistica",
                table: "Telemetries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAt",
                schema: "GestionLogistica",
                table: "Telemetries",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "GestionLogistica",
                table: "Telemetries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "Version",
                schema: "GestionLogistica",
                table: "Telemetries",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddForeignKey(
                name: "FK_Telemetries_CargoManifests_CargoManifestId",
                schema: "GestionLogistica",
                table: "Telemetries",
                column: "CargoManifestId",
                principalSchema: "GestionLogistica",
                principalTable: "CargoManifests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Telemetries_CargoManifests_CargoManifestId",
                schema: "GestionLogistica",
                table: "Telemetries");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "GestionLogistica",
                table: "Telemetries");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "GestionLogistica",
                table: "Telemetries");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "GestionLogistica",
                table: "Telemetries");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "GestionLogistica",
                table: "Telemetries");

            migrationBuilder.DropColumn(
                name: "Version",
                schema: "GestionLogistica",
                table: "Telemetries");

            migrationBuilder.AddForeignKey(
                name: "FK_Telemetries_CargoManifests_CargoManifestId",
                schema: "GestionLogistica",
                table: "Telemetries",
                column: "CargoManifestId",
                principalSchema: "GestionLogistica",
                principalTable: "CargoManifests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
