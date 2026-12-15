using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class InitialDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "GestionFinca");

            migrationBuilder.EnsureSchema(
                name: "GestionCosecha");

            migrationBuilder.CreateTable(
                name: "CropVarieties",
                schema: "GestionFinca",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CropVarieties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Farms",
                schema: "GestionFinca",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Location_Latitude = table.Column<double>(type: "float", nullable: false),
                    Location_Longitude = table.Column<double>(type: "float", nullable: false),
                    Location_Altitude = table.Column<double>(type: "float", nullable: true),
                    Location_Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Farms", x => x.Id);
                });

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
                name: "OutboxMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CorrelationId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    Error = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Supervisors",
                schema: "GestionCosecha",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supervisors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plots",
                schema: "GestionFinca",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Hectares = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OperativeStatus = table.Column<int>(type: "int", nullable: false),
                    FarmId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CropVarietyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plots_CropVarieties_CropVarietyId",
                        column: x => x.CropVarietyId,
                        principalSchema: "GestionFinca",
                        principalTable: "CropVarieties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Plots_Farms_FarmId",
                        column: x => x.FarmId,
                        principalSchema: "GestionFinca",
                        principalTable: "Farms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Gangs",
                schema: "GestionCosecha",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    SupervisorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FarmId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gangs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gangs_Farms_FarmId",
                        column: x => x.FarmId,
                        principalSchema: "GestionFinca",
                        principalTable: "Farms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gangs_Supervisors_SupervisorId",
                        column: x => x.SupervisorId,
                        principalSchema: "GestionCosecha",
                        principalTable: "Supervisors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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

            migrationBuilder.CreateTable(
                name: "HarvestOrders",
                schema: "GestionCosecha",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateTimeStart = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CumulativeKilograms = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    EstimatedGoalKilograms = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Observations = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CutType = table.Column<int>(type: "int", nullable: false),
                    PlotId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GangId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HarvestOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HarvestOrders_Gangs_GangId",
                        column: x => x.GangId,
                        principalSchema: "GestionCosecha",
                        principalTable: "Gangs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HarvestOrders_Plots_PlotId",
                        column: x => x.PlotId,
                        principalSchema: "GestionFinca",
                        principalTable: "Plots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Operators",
                schema: "GestionCosecha",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    GangId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Operators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Operators_Gangs_GangId",
                        column: x => x.GangId,
                        principalSchema: "GestionCosecha",
                        principalTable: "Gangs",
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
                name: "IX_CropVarieties_Name",
                schema: "GestionFinca",
                table: "CropVarieties",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Farms_Name_Code",
                schema: "GestionFinca",
                table: "Farms",
                columns: new[] { "Name", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FertilizerProducts_Name",
                schema: "GestionFinca",
                table: "FertilizerProducts",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gangs_Code",
                schema: "GestionCosecha",
                table: "Gangs",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gangs_FarmId",
                schema: "GestionCosecha",
                table: "Gangs",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_Gangs_SupervisorId",
                schema: "GestionCosecha",
                table: "Gangs",
                column: "SupervisorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HarvestOrders_GangId",
                schema: "GestionCosecha",
                table: "HarvestOrders",
                column: "GangId");

            migrationBuilder.CreateIndex(
                name: "IX_HarvestOrders_PlotId",
                schema: "GestionCosecha",
                table: "HarvestOrders",
                column: "PlotId");

            migrationBuilder.CreateIndex(
                name: "IX_Operators_GangId",
                schema: "GestionCosecha",
                table: "Operators",
                column: "GangId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ProcessedAt_OccurredAt",
                table: "OutboxMessages",
                columns: new[] { "ProcessedAt", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Plots_Code",
                schema: "GestionFinca",
                table: "Plots",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Plots_CropVarietyId",
                schema: "GestionFinca",
                table: "Plots",
                column: "CropVarietyId");

            migrationBuilder.CreateIndex(
                name: "IX_Plots_FarmId",
                schema: "GestionFinca",
                table: "Plots",
                column: "FarmId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationsFertilizers",
                schema: "GestionFinca");

            migrationBuilder.DropTable(
                name: "HarvestOrders",
                schema: "GestionCosecha");

            migrationBuilder.DropTable(
                name: "Operators",
                schema: "GestionCosecha");

            migrationBuilder.DropTable(
                name: "OutboxMessages");

            migrationBuilder.DropTable(
                name: "FertilizerProducts",
                schema: "GestionFinca");

            migrationBuilder.DropTable(
                name: "Plots",
                schema: "GestionFinca");

            migrationBuilder.DropTable(
                name: "Gangs",
                schema: "GestionCosecha");

            migrationBuilder.DropTable(
                name: "CropVarieties",
                schema: "GestionFinca");

            migrationBuilder.DropTable(
                name: "Farms",
                schema: "GestionFinca");

            migrationBuilder.DropTable(
                name: "Supervisors",
                schema: "GestionCosecha");
        }
    }
}
