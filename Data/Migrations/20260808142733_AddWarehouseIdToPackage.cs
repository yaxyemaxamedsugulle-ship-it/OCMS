using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OCMS2.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWarehouseIdToPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WarehouseId",
                table: "Packages",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Packages_WarehouseId",
                table: "Packages",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Packages_Warehouses_WarehouseId",
                table: "Packages",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "WarehouseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Packages_Warehouses_WarehouseId",
                table: "Packages");

            migrationBuilder.DropIndex(
                name: "IX_Packages_WarehouseId",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "Packages");
        }
    }
}
