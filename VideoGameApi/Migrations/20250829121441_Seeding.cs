using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VideoGameApi.Migrations
{
    /// <inheritdoc />
    public partial class Seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "VideoGames",
                columns: new[] { "Id", "Developer", "Platform", "Publisher", "Title" },
                values: new object[,]
                {
                    { 1, "PS5", "Windows,PS5", "Sony", "Spider Man 2" },
                    { 2, "Avalanche Software", "PC, PS4, PS5, Xbox One, Xbox Series X/S, Nintendo Switch", "Warner Bros. Games", "Hogwarts Legacy" },
                    { 3, "CD Projekt Red", "PC, PS4, PS5, Xbox One, Xbox Series X/S", "CD Projekt", "Cyberpunk 2077" },
                    { 4, "Rockstar Studios", "PC, PS4, Xbox One", "Rockstar Games", "Red Dead Redemption 2" },
                    { 5, "Santa Monica Studio", "PS4, PS5", "Sony Interactive Entertainment", "God of War Ragnarök" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VideoGames",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VideoGames",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VideoGames",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "VideoGames",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "VideoGames",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
