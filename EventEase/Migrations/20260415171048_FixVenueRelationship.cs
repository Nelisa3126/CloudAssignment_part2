using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventEase.Migrations
{
    /// <inheritdoc />
    public partial class FixVenueRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Venue_Venue_Id1",
                table: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_Booking_Venue_Id1",
                table: "Booking");

            migrationBuilder.DropColumn(
                name: "Venue_Id1",
                table: "Booking");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_Venue_Id",
                table: "Booking",
                column: "Venue_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Venue_Venue_Id",
                table: "Booking",
                column: "Venue_Id",
                principalTable: "Venue",
                principalColumn: "Venue_Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Venue_Venue_Id",
                table: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_Booking_Venue_Id",
                table: "Booking");

            migrationBuilder.AddColumn<int>(
                name: "Venue_Id1",
                table: "Booking",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Booking_Venue_Id1",
                table: "Booking",
                column: "Venue_Id1");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Venue_Venue_Id1",
                table: "Booking",
                column: "Venue_Id1",
                principalTable: "Venue",
                principalColumn: "Venue_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
