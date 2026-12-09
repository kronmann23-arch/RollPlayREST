using Microsoft.EntityFrameworkCore;
using RollPlayREST.Datas;
using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace XunitTestRollPlay
{
    public class UnitTest1
    {
        [Fact]
        public void Test_Add_DiceGame()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new RollPlayDbContext(options);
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
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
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
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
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
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var repository = new DiceGameRepository(context);

            // Act
            var game = repository.Get(999);

            // Assert
            Assert.Null(game);
        }

        [Fact]
        public void Test_GetAll_DiceRolls()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new RollPlayDbContext(options);
            var repository = new DiceRollRepository(context);

            var diceRoll1 = new DiceRoll
            {
                Id = 1,
                DiceGameId = 1,
                PlayerNumber = 2,
                Value = 6,
                RolledAt = DateTime.UtcNow
            };

            var diceRoll2 = new DiceRoll
            {
                Id = 2,
                DiceGameId = 1,
                PlayerNumber = 1,
                Value = 5,
                RolledAt = DateTime.UtcNow
            };

            context.DiceRolls.Add(diceRoll1);
            context.DiceRolls.Add(diceRoll2);
            context.SaveChanges();

            // Act
            var allDiceRolls = repository.GetAll();

            // Assert
            Assert.NotNull(allDiceRolls);
            Assert.Equal(2, allDiceRolls.Count());
        }

        [Fact]
        public void Test_GetAll_Nonexistent_DiceRolls()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var repository = new DiceRollRepository(context);
            // Act
            var allDiceRolls = repository.GetAll();
            // Assert
            Assert.NotNull(allDiceRolls);
            Assert.Empty(allDiceRolls);
        }

        [Fact]
        public void Test_Choose_Multiple_Dice()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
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
        public void Test_SameUser_InTwoGames_StaysInBoth()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            int firstGameId;
            int secondGameId;
            using (var context = new RollPlayDbContext(options))
            {
                var repository = new DiceGameRepository(context);
                var user = new User { Username = "frederik", Password = "hemmeligt123" };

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
