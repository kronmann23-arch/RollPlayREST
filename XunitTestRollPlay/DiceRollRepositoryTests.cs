using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace XunitTestRollPlay
{
    public class DiceRollRepositoryTests
    {
        [Fact]
        public void Test_GetAll_DiceRolls()
        {
            // Arrange
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
            var repository = new DiceRollRepository(context);
            // Act
            var allDiceRolls = repository.GetAll();
            // Assert
            Assert.NotNull(allDiceRolls);
            Assert.Empty(allDiceRolls);
        }
    }
}
