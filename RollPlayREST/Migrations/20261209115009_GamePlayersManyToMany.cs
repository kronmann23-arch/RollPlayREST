using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RollPlayREST.Migrations
{
    /// <inheritdoc />
    public partial class GamePlayersManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_DiceGame_DiceGameId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_DiceGameId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DiceGameId",
                table: "Users");

            migrationBuilder.CreateTable(
                name: "DiceGameUser",
                columns: table => new
                {
                    DiceGameId = table.Column<int>(type: "int", nullable: false),
                    PlayersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiceGameUser", x => new { x.DiceGameId, x.PlayersId });
                    table.ForeignKey(
                        name: "FK_DiceGameUser_DiceGame_DiceGameId",
                        column: x => x.DiceGameId,
                        principalTable: "DiceGame",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DiceGameUser_Users_PlayersId",
                        column: x => x.PlayersId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DiceGameUser_PlayersId",
                table: "DiceGameUser",
                column: "PlayersId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiceGameUser");

            migrationBuilder.AddColumn<int>(
                name: "DiceGameId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_DiceGameId",
                table: "Users",
                column: "DiceGameId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_DiceGame_DiceGameId",
                table: "Users",
                column: "DiceGameId",
                principalTable: "DiceGame",
                principalColumn: "Id");
        }
    }
}
