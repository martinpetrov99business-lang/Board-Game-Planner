using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardGamePlanner.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Venues_Name",
                table: "Venues",
                column: "Name",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Venue_Capacity",
                table: "Venues",
                sql: "[Capacity] > 0");

            migrationBuilder.CreateIndex(
                name: "IX_Games_Title",
                table: "Games",
                column: "Title",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Game_PlayerRange",
                table: "Games",
                sql: "[MinPlayers] <= [MaxPlayers]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Venues_Name",
                table: "Venues");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Venue_Capacity",
                table: "Venues");

            migrationBuilder.DropIndex(
                name: "IX_Games_Title",
                table: "Games");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Game_PlayerRange",
                table: "Games");
        }
    }
}
