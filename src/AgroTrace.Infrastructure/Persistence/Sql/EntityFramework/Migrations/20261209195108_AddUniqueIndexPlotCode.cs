using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexPlotCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "GestionFinca",
                table: "Plots",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Plots_Code",
                schema: "GestionFinca",
                table: "Plots",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Plots_Code",
                schema: "GestionFinca",
                table: "Plots");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                schema: "GestionFinca",
                table: "Plots",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
