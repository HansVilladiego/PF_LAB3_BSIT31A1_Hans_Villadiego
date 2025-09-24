using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GreedIslandCards.Migrations
{
    /// <inheritdoc />
    public partial class InitialCardSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rarity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CharacterImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CardNumber = table.Column<int>(type: "int", nullable: true),
                    CardType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cards", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "Id", "CardNumber", "CardType", "CharacterImageUrl", "DateCreated", "Description", "Name", "Rarity", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "Spell", "https://example.com/accompany.jpg", new DateTime(2025, 9, 24, 17, 38, 25, 447, DateTimeKind.Local).AddTicks(2420), "Move to target player's location", "Accompany", "D-30", null },
                    { 2, 2, "Spell", "https://example.com/magnetic.jpg", new DateTime(2025, 9, 24, 17, 38, 25, 452, DateTimeKind.Local).AddTicks(2411), "Attracts metallic objects", "Magnetic Force", "C-20", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cards");
        }
    }
}
