using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddFertilizerProductsAndApplications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FertilizerProducts",
                schema: "GestionFinca",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FertilizerProducts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationsFertilizers",
                schema: "GestionFinca",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Dose = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DateTimeStartApplyAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DateTimeFinishGracePeriod = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    DaysGracePeriod = table.Column<int>(type: "int", nullable: false),
                    Observation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FertilizerProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationsFertilizers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationsFertilizers_FertilizerProducts_FertilizerProductId",
                        column: x => x.FertilizerProductId,
                        principalSchema: "GestionFinca",
                        principalTable: "FertilizerProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationsFertilizers_Plots_PlotId",
                        column: x => x.PlotId,
                        principalSchema: "GestionFinca",
                        principalTable: "Plots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationsFertilizers_FertilizerProductId",
                schema: "GestionFinca",
                table: "ApplicationsFertilizers",
                column: "FertilizerProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationsFertilizers_PlotId",
                schema: "GestionFinca",
                table: "ApplicationsFertilizers",
                column: "PlotId");

            migrationBuilder.CreateIndex(
                name: "IX_FertilizerProducts_Name",
                schema: "GestionFinca",
                table: "FertilizerProducts",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationsFertilizers",
                schema: "GestionFinca");

            migrationBuilder.DropTable(
                name: "FertilizerProducts",
                schema: "GestionFinca");
        }
    }
}
