using RollPlayREST.Datas;
using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace XunitTestRollPlay
{
    public class DiceGameRepositoryTests
    {
        [Fact]
        public void Test_Add_DiceGame()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var repository = new DiceGameRepository(context);

            var game = new DiceGame
            {
                Id = 1,
                Players = new List<User>(),
                NumberOfDice = new List<Dice>()
            };
            // Act
            var addedGame = repository.Add(game);
            // Assert
            Assert.NotNull(addedGame);
            Assert.Equal(game.Id, addedGame.Id);
            Assert.Single(context.DiceGame);
        }

        [Fact]
        public void Test_GetAll_DiceGames()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var repository = new DiceGameRepository(context);
            repository.Add(new DiceGame { Players = new List<User>(), NumberOfDice = new List<Dice> { new Dice { Sides = 6 } } });
            repository.Add(new DiceGame { Players = new List<User>(), NumberOfDice = new List<Dice>() });
            // Act
            var allGames = repository.GetAll();
            // Assert
            Assert.Equal(2, allGames.Count());
        }

        [Fact]
        public void Test_Get_DiceGame_ById_IncludesDice()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var repository = new DiceGameRepository(context);
            var added = repository.Add(new DiceGame { Players = new List<User>(), NumberOfDice = new List<Dice> { new Dice { Sides = 6 } } });
            // Act
            var game = repository.Get(added.Id);
            // Assert
            Assert.NotNull(game);
            Assert.Equal(added.Id, game.Id);
            Assert.Single(game.NumberOfDice);
        }

        [Fact]
        public void Test_Get_Nonexistent_DiceGame_ReturnsNull()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var repository = new DiceGameRepository(context);
            // Act
            var game = repository.Get(999);
            // Assert
            Assert.Null(game);
        }

        [Fact]
        public void Test_Choose_Multiple_Dice()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var repository = new DiceGameRepository(context);
            var game = new DiceGame
            {
                Id = 1,
                Players = new List<User>(),
                NumberOfDice = new List<Dice>
                {
                    new Dice { Sides = 6 },
                    new Dice { Sides = 6 },
                    new Dice { Sides = 6 }
                }
            };
            repository.Add(game);
            // Act
            var retrievedGame = repository.Get(game.Id);
            // Assert
            Assert.NotNull(retrievedGame);
            Assert.Equal(3, retrievedGame.NumberOfDice.Count);
        }

        [Fact]
        public void Test_Get_ReturnsPlayersByPlayerNumberInTheOrderTheyWereAdded()
        {
            // Arrange
            var options = TestDb.CreateOptions();
            int gameId;
            using (var context = new RollPlayDbContext(options))
            {
                var anna = TestUsers.Add(context, "anna");
                var bo = TestUsers.Add(context, "bo");
                var creator = TestUsers.Add(context, "frederik");
                gameId = new DiceGameRepository(context).Add(new DiceGame { Players = [creator, bo, anna] }).Id;
            }

            // Act
            using (var context = new RollPlayDbContext(options))
            {
                var game = new DiceGameRepository(context).Get(gameId);

                // Assert
                Assert.Equal(["frederik", "bo", "anna"], game!.Players.Select(p => p.Username));
                Assert.Equal([1, 2, 3], game.GamePlayers
                    .OrderBy(gp => game.Players.FindIndex(p => p.Id == gp.UserId))
                    .Select(gp => gp.PlayerNumber));
            }
        }

        [Fact]
        public void Test_SameUser_InTwoGames_StaysInBoth()
        {
            var options = TestDb.CreateOptions();
            int firstGameId;
            int secondGameId;
            using (var context = new RollPlayDbContext(options))
            {
                var repository = new DiceGameRepository(context);
                var user = new User { Username = "frederik", PasswordHash = "hash1" };
                // Act
                var firstGame = repository.Add(new DiceGame { Players = new List<User> { user }, NumberOfDice = new List<Dice>() });
                var secondGame = repository.Add(new DiceGame { Players = new List<User> { user }, NumberOfDice = new List<Dice>() });
                firstGameId = firstGame.Id;
                secondGameId = secondGame.Id;
            }

            // Assert
            using (var context = new RollPlayDbContext(options))
            {
                var repository = new DiceGameRepository(context);
                Assert.Single(repository.Get(firstGameId)!.Players);
                Assert.Single(repository.Get(secondGameId)!.Players);
                Assert.Single(context.Users);
            }
        }
    }
}
