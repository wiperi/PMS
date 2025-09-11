using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PMS.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class fix1ToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaintProductStocks_PaintProducts_ProductId",
                table: "PaintProductStocks");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "PaintProductStocks",
                newName: "PaintProductId");

            migrationBuilder.RenameIndex(
                name: "IX_PaintProductStocks_ProductId",
                table: "PaintProductStocks",
                newName: "IX_PaintProductStocks_PaintProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaintProductStocks_PaintProducts_PaintProductId",
                table: "PaintProductStocks",
                column: "PaintProductId",
                principalTable: "PaintProducts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaintProductStocks_PaintProducts_PaintProductId",
                table: "PaintProductStocks");

            migrationBuilder.RenameColumn(
                name: "PaintProductId",
                table: "PaintProductStocks",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_PaintProductStocks_PaintProductId",
                table: "PaintProductStocks",
                newName: "IX_PaintProductStocks_ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaintProductStocks_PaintProducts_ProductId",
                table: "PaintProductStocks",
                column: "ProductId",
                principalTable: "PaintProducts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
