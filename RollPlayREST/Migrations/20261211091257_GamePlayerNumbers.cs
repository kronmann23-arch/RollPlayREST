using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RollPlayREST.Migrations
{
    /// <inheritdoc />
    public partial class GamePlayerNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_DiceGameUser_DiceGame_DiceGameId", table: "DiceGameUser");
            migrationBuilder.DropForeignKey(name: "FK_DiceGameUser_Users_PlayersId", table: "DiceGameUser");
            migrationBuilder.DropPrimaryKey(name: "PK_DiceGameUser", table: "DiceGameUser");
            migrationBuilder.DropIndex(name: "IX_DiceGameUser_PlayersId", table: "DiceGameUser");

            migrationBuilder.RenameTable(name: "DiceGameUser", newName: "GamePlayers");
            migrationBuilder.RenameColumn(name: "PlayersId", table: "GamePlayers", newName: "UserId");

            migrationBuilder.AddColumn<int>(
                name: "PlayerNumber",
                table: "GamePlayers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
                UPDATE gp SET PlayerNumber = numbered.Number
                FROM GamePlayers gp
                JOIN (SELECT DiceGameId, UserId,
                             ROW_NUMBER() OVER (PARTITION BY DiceGameId ORDER BY UserId) AS Number
                      FROM GamePlayers) numbered
                  ON numbered.DiceGameId = gp.DiceGameId AND numbered.UserId = gp.UserId;");

            migrationBuilder.AddPrimaryKey(name: "PK_GamePlayers", table: "GamePlayers", columns: new[] { "DiceGameId", "UserId" });
            migrationBuilder.AddForeignKey(
                name: "FK_GamePlayers_DiceGame_DiceGameId",
                table: "GamePlayers",
                column: "DiceGameId",
                principalTable: "DiceGame",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
            migrationBuilder.AddForeignKey(
                name: "FK_GamePlayers_Users_UserId",
                table: "GamePlayers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
            migrationBuilder.CreateIndex(
                name: "IX_GamePlayers_DiceGameId_PlayerNumber",
                table: "GamePlayers",
                columns: new[] { "DiceGameId", "PlayerNumber" },
                unique: true);
            migrationBuilder.CreateIndex(name: "IX_GamePlayers_UserId", table: "GamePlayers", column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_GamePlayers_DiceGame_DiceGameId", table: "GamePlayers");
            migrationBuilder.DropForeignKey(name: "FK_GamePlayers_Users_UserId", table: "GamePlayers");
            migrationBuilder.DropPrimaryKey(name: "PK_GamePlayers", table: "GamePlayers");
            migrationBuilder.DropIndex(name: "IX_GamePlayers_DiceGameId_PlayerNumber", table: "GamePlayers");
            migrationBuilder.DropIndex(name: "IX_GamePlayers_UserId", table: "GamePlayers");
            migrationBuilder.DropColumn(name: "PlayerNumber", table: "GamePlayers");

            migrationBuilder.RenameColumn(name: "UserId", table: "GamePlayers", newName: "PlayersId");
            migrationBuilder.RenameTable(name: "GamePlayers", newName: "DiceGameUser");

            migrationBuilder.AddPrimaryKey(name: "PK_DiceGameUser", table: "DiceGameUser", columns: new[] { "DiceGameId", "PlayersId" });
            migrationBuilder.AddForeignKey(
                name: "FK_DiceGameUser_DiceGame_DiceGameId",
                table: "DiceGameUser",
                column: "DiceGameId",
                principalTable: "DiceGame",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
            migrationBuilder.AddForeignKey(
                name: "FK_DiceGameUser_Users_PlayersId",
                table: "DiceGameUser",
                column: "PlayersId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
            migrationBuilder.CreateIndex(name: "IX_DiceGameUser_PlayersId", table: "DiceGameUser", column: "PlayersId");
        }
    }
}
