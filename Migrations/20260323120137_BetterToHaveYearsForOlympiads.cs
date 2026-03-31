using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Olympics.Migrations
{
    /// <inheritdoc />
    public partial class BetterToHaveYearsForOlympiads : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ISO_Code",
                table: "Countries");

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "Olympiads",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Year",
                table: "Olympiads");

            migrationBuilder.AddColumn<string>(
                name: "ISO_Code",
                table: "Countries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
