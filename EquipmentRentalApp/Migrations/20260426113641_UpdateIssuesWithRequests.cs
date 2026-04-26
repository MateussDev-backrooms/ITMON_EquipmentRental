using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquipmentRentalApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIssuesWithRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RentalRequests_EquipmentItems_EquipmentId",
                table: "RentalRequests");

            migrationBuilder.DropIndex(
                name: "IX_RentalRequests_EquipmentId",
                table: "RentalRequests");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "RentalRequests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "RentalRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RentalRequests_EquipmentId",
                table: "RentalRequests",
                column: "EquipmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_RentalRequests_EquipmentItems_EquipmentId",
                table: "RentalRequests",
                column: "EquipmentId",
                principalTable: "EquipmentItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
