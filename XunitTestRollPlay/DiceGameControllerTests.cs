using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RollPlayREST.Controllers;
using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace XunitTestRollPlay
{
    public class DiceGameControllerTests
    {
        [Fact]
        public void Test_Post_CreatorAndChosenPlayer_GameHasEachOnceWithCreatorFirst()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            var friend = TestUsers.Add(context, "anna");
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context));
            TestUsers.LogIn(controller, creator);
            var game = new DiceGame { NumberOfDice = [new Dice { Sides = 6 }], PlayerIds = [friend.Id, friend.Id, creator.Id] };
            // Act
            var result = controller.Post(game);
            // Assert
            var created = Assert.IsType<CreatedResult>(result.Result);
            var saved = Assert.Single(context.DiceGame);
            Assert.Equal(["frederik", "anna"], saved.Players.Select(p => p.Username));
            Assert.DoesNotContain("hash-of-", JsonSerializer.Serialize(created.Value));
        }

        [Fact]
        public void Test_Post_MoreThanFourPlayers_ReturnsBadRequestAndIsNotSaved()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            var others = new[] { "anna", "bo", "carl", "dorte" }.Select(name => TestUsers.Add(context, name).Id).ToList();
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context));
            TestUsers.LogIn(controller, creator);
            var game = new DiceGame { NumberOfDice = [new Dice { Sides = 6 }], PlayerIds = others };
            // Act
            var result = controller.Post(game);
            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Et spil kan højst have 4 spillere.", badRequest.Value);
            Assert.Empty(context.DiceGame);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Test_Post_NoOtherPlayer_ReturnsBadRequestAndIsNotSaved(bool creatorPicksThemself)
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context));
            TestUsers.LogIn(controller, creator);
            var game = new DiceGame { NumberOfDice = [new Dice { Sides = 6 }], PlayerIds = creatorPicksThemself ? [creator.Id] : [] };
            // Act
            var result = controller.Post(game);
            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.False(string.IsNullOrWhiteSpace(badRequest.Value as string));
            Assert.Empty(context.DiceGame);
        }
    }
}
