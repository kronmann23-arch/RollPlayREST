using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RollPlayREST.Migrations
{
    /// <inheritdoc />
    public partial class AddGameEndCondition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EndCondition",
                table: "DiceGame",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "target-score");

            migrationBuilder.AddColumn<int>(
                name: "EndConditionValue",
                table: "DiceGame",
                type: "int",
                nullable: false,
                defaultValue: 50);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndCondition",
                table: "DiceGame");

            migrationBuilder.DropColumn(
                name: "EndConditionValue",
                table: "DiceGame");
        }
    }
}
