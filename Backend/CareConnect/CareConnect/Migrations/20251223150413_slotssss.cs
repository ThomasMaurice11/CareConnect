using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareConnect.Migrations
{
    /// <inheritdoc />
    public partial class slotssss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Slots_OperatingHours_OperatingHoursId",
                table: "Slots");

            migrationBuilder.AddForeignKey(
                name: "FK_Slots_OperatingHours_OperatingHoursId",
                table: "Slots",
                column: "OperatingHoursId",
                principalTable: "OperatingHours",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Slots_OperatingHours_OperatingHoursId",
                table: "Slots");

            migrationBuilder.AddForeignKey(
                name: "FK_Slots_OperatingHours_OperatingHoursId",
                table: "Slots",
                column: "OperatingHoursId",
                principalTable: "OperatingHours",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
