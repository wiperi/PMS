using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PMS.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class DropColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "PaintProducts");

            migrationBuilder.DropColumn(
                name: "SeriesId",
                table: "PaintProducts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "PaintProducts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SeriesId",
                table: "PaintProducts",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
