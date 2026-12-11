using Microsoft.AspNetCore.Mvc;
using RollPlayREST.Controllers;
using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace XunitTestRollPlay
{
    public class DiceRollControllerTests
    {
        [Theory]
        [InlineData(1, 6, true)]
        [InlineData(2, 1, true)]
        [InlineData(1, 7, false)]
        [InlineData(1, 0, false)]
        [InlineData(0, 3, false)]
        [InlineData(3, 3, false)]
        public void Test_Post_AcceptsOnlyRollsThatFitTheGame(int playerNumber, int value, bool isValid)
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var game = new DiceGameRepository(context).Add(new DiceGame
            {
                Players = [TestUsers.Add(context, "frederik"), TestUsers.Add(context, "anna")],
                NumberOfDice = [new Dice { Sides = 6 }]
            });
            var controller = new DiceRollController(new DiceRollRepository(context), new DiceGameRepository(context));
            // Act
            var result = controller.Post(new DiceRoll { DiceGameId = game.Id, PlayerNumber = playerNumber, Value = value });
            // Assert
            if (isValid)
            {
                Assert.IsType<CreatedResult>(result.Result);
                Assert.Single(context.DiceRolls);
            }
            else
            {
                Assert.IsType<BadRequestObjectResult>(result.Result);
                Assert.Empty(context.DiceRolls);
            }
        }

        [Fact]
        public void Test_Post_UnknownGame_ReturnsBadRequestAndIsNotSaved()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var controller = new DiceRollController(new DiceRollRepository(context), new DiceGameRepository(context));
            // Act
            var result = controller.Post(new DiceRoll { DiceGameId = 999, PlayerNumber = 1, Value = 3 });
            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Empty(context.DiceRolls);
        }
    }
}
