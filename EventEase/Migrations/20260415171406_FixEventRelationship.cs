using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventEase.Migrations
{
    /// <inheritdoc />
    public partial class FixEventRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Event_Event_Id1",
                table: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_Booking_Event_Id1",
                table: "Booking");

            migrationBuilder.DropColumn(
                name: "Event_Id1",
                table: "Booking");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_Event_Id",
                table: "Booking",
                column: "Event_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Event_Event_Id",
                table: "Booking",
                column: "Event_Id",
                principalTable: "Event",
                principalColumn: "Event_Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Event_Event_Id",
                table: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_Booking_Event_Id",
                table: "Booking");

            migrationBuilder.AddColumn<int>(
                name: "Event_Id1",
                table: "Booking",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Booking_Event_Id1",
                table: "Booking",
                column: "Event_Id1");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Event_Event_Id1",
                table: "Booking",
                column: "Event_Id1",
                principalTable: "Event",
                principalColumn: "Event_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
