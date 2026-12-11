using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RollPlayREST.Migrations
{
    /// <inheritdoc />
    public partial class AddGameHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompletedGames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiceGameId = table.Column<int>(type: "int", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WinnerUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompletedGames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompletedGames_DiceGame_DiceGameId",
                        column: x => x.DiceGameId,
                        principalTable: "DiceGame",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompletedGames_Users_WinnerUserId",
                        column: x => x.WinnerUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GameParticipantResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompletedGameId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PlayerNumber = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameParticipantResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameParticipantResults_CompletedGames_CompletedGameId",
                        column: x => x.CompletedGameId,
                        principalTable: "CompletedGames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GameParticipantResults_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompletedGames_DiceGameId",
                table: "CompletedGames",
                column: "DiceGameId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompletedGames_WinnerUserId",
                table: "CompletedGames",
                column: "WinnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GameParticipantResults_CompletedGameId",
                table: "GameParticipantResults",
                column: "CompletedGameId");

            migrationBuilder.CreateIndex(
                name: "IX_GameParticipantResults_UserId",
                table: "GameParticipantResults",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameParticipantResults");

            migrationBuilder.DropTable(
                name: "CompletedGames");
        }
    }
}
