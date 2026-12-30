using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddCropVarietyTypeToCropVariety : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Type",
                schema: "GestionFinca",
                table: "CropVarieties",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE [GestionFinca].[CropVarieties] SET [Type] = 'Hass' WHERE [Name] = N'Aguacate Hass';
                UPDATE [GestionFinca].[CropVarieties] SET [Type] = 'Gulupa' WHERE [Name] = N'Aguacate Gulupa';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                schema: "GestionFinca",
                table: "CropVarieties");
        }
    }
}
