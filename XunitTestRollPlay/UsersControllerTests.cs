using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RollPlayREST.Controllers;
using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace XunitTestRollPlay
{
    public class UsersControllerTests
    {
        [Fact]
        public void Test_Get_ReturnsOtherUsersWithoutPasswordHashes()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var creator = TestUsers.Add(context, "frederik");
            TestUsers.Add(context, "anna");
            TestUsers.Add(context, "bo");
            var controller = new UsersController(new UserRepository(context), new CompletedGameRepository(context));
            TestUsers.LogIn(controller, creator);
            // Act
            var result = controller.Get();
            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            string body = JsonSerializer.Serialize(ok.Value);
            Assert.Contains("anna", body);
            Assert.Contains("bo", body);
            Assert.DoesNotContain("frederik", body);
            Assert.DoesNotContain("hash-of-", body);
        }

        [Fact]
        public void Test_GetHistory_ReturnsOnlyTheUsersFinishedGamesNewestFirst()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var frederik = TestUsers.Add(context, "frederik");
            var anna = TestUsers.Add(context, "anna");
            var bo = TestUsers.Add(context, "bo");
            var games = new DiceGameRepository(context);
            var olderGame = games.Add(new DiceGame { Players = [frederik, anna] });
            var othersGame = games.Add(new DiceGame { Players = [anna, bo] });
            var newerGame = games.Add(new DiceGame { Players = [bo, frederik] });
            games.Add(new DiceGame { Players = [frederik, bo] });
            var completedGames = new CompletedGameRepository(context);
            completedGames.Add(Finished(olderGame, new DateTime(2026, 12, 1), winner: anna, (frederik, 10), (anna, 20)));
            completedGames.Add(Finished(othersGame, new DateTime(2026, 12, 2), winner: bo, (anna, 5), (bo, 8)));
            completedGames.Add(Finished(newerGame, new DateTime(2026, 12, 3), winner: null, (bo, 7), (frederik, 7)));
            var controller = new UsersController(new UserRepository(context), completedGames);
            TestUsers.LogIn(controller, anna);
            // Act
            var result = controller.GetHistory("frederik");
            // Assert
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var history = Assert.IsAssignableFrom<IEnumerable<GameHistoryEntry>>(ok.Value).ToList();
            Assert.Equal([newerGame.Id, olderGame.Id], history.Select(h => h.GameId));
            Assert.Null(history[0].Winner);
            Assert.Equal("anna", history[1].Winner);
            Assert.Equal([("frederik", 1, 10), ("anna", 2, 20)],
                history[1].Players.Select(p => (p.Username, p.PlayerNumber, p.Score)));
        }

        private static CompletedGame Finished(DiceGame game, DateTime completedAt, User? winner, params (User User, int Score)[] scores)
        {
            return new CompletedGame
            {
                DiceGameId = game.Id,
                CompletedAt = completedAt,
                WinnerUserId = winner?.Id,
                Results = scores.Select((s, index) => new GameParticipantResult
                {
                    UserId = s.User.Id,
                    PlayerNumber = index + 1,
                    Score = s.Score
                }).ToList()
            };
        }
    }
}
