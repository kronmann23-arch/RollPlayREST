using System.Text.Json;
using Microsoft.EntityFrameworkCore;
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
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context), new CompletedGameRepository(context));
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
        public void Test_PostResult_SavesScoresAndWinnerOnlyOnce()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            var friend = TestUsers.Add(context, "anna");
            var game = new DiceGameRepository(context).Add(new DiceGame { Players = [creator, friend] });
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context), new CompletedGameRepository(context));
            TestUsers.LogIn(controller, creator);
            var result = new GameResultRequest { Scores = [new PlayerScore { PlayerNumber = 1, Score = 12 }, new PlayerScore { PlayerNumber = 2, Score = 30 }] };
            // Act
            var first = controller.PostResult(game.Id, result);
            var second = controller.PostResult(game.Id, result);
            // Assert
            Assert.IsType<CreatedResult>(first);
            Assert.IsType<ConflictObjectResult>(second);
            var saved = Assert.Single(context.CompletedGames.Include(c => c.Results));
            Assert.Equal(game.Id, saved.DiceGameId);
            Assert.Equal(friend.Id, saved.WinnerUserId);
            Assert.Equal([(creator.Id, 1, 12), (friend.Id, 2, 30)],
                saved.Results.OrderBy(r => r.PlayerNumber).Select(r => (r.UserId, r.PlayerNumber, r.Score)));
        }

        [Fact]
        public void Test_PostResult_ScoresNotMatchingThePlayers_ReturnsBadRequestAndIsNotSaved()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            var friend = TestUsers.Add(context, "anna");
            var game = new DiceGameRepository(context).Add(new DiceGame { Players = [creator, friend] });
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context), new CompletedGameRepository(context));
            TestUsers.LogIn(controller, creator);
            var result = new GameResultRequest { Scores = [new PlayerScore { PlayerNumber = 1, Score = 12 }, new PlayerScore { PlayerNumber = 3, Score = 30 }] };
            // Act
            var response = controller.PostResult(game.Id, result);
            // Assert
            Assert.IsType<BadRequestObjectResult>(response);
            Assert.Empty(context.CompletedGames);
        }

        [Fact]
        public void Test_Stop_ByCreator_StopsTheGameOnceAndRejectsLaterRolls()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            var friend = TestUsers.Add(context, "anna");
            var game = new DiceGameRepository(context).Add(new DiceGame { Players = [creator, friend], NumberOfDice = [new Dice { Sides = 6 }] });
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context), new CompletedGameRepository(context));
            var rolls = new DiceRollController(new DiceRollRepository(context), new DiceGameRepository(context));
            TestUsers.LogIn(controller, creator);
            // Act
            var first = controller.Stop(game.Id);
            var second = controller.Stop(game.Id);
            var roll = rolls.Post(new DiceRoll { DiceGameId = game.Id, PlayerNumber = 1, Value = 3 });
            // Assert
            var stopped = Assert.IsType<DiceGame>(Assert.IsType<OkObjectResult>(first.Result).Value);
            Assert.NotNull(stopped.StoppedAt);
            Assert.NotNull(context.DiceGame.Single().StoppedAt);
            Assert.IsType<ConflictObjectResult>(second.Result);
            Assert.IsType<BadRequestObjectResult>(roll.Result);
            Assert.Empty(context.DiceRolls);
        }

        [Fact]
        public void Test_Stop_ByOtherPlayer_ReturnsForbidAndTheGameGoesOn()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            var friend = TestUsers.Add(context, "anna");
            var game = new DiceGameRepository(context).Add(new DiceGame { Players = [creator, friend] });
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context), new CompletedGameRepository(context));
            TestUsers.LogIn(controller, friend);
            // Act
            var result = controller.Stop(game.Id);
            // Assert
            Assert.IsType<ForbidResult>(result.Result);
            Assert.Null(context.DiceGame.Single().StoppedAt);
        }

        [Fact]
        public void Test_Post_MoreThanFourPlayers_ReturnsBadRequestAndIsNotSaved()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            var others = new[] { "anna", "bo", "carl", "dorte" }.Select(name => TestUsers.Add(context, name).Id).ToList();
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context), new CompletedGameRepository(context));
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
            var controller = new DiceGameController(new DiceGameRepository(context), new UserRepository(context), new CompletedGameRepository(context));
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
