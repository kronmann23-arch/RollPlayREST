using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using RollPlayREST.Controllers;
using RollPlayREST.Datas;
using RollPlayREST.Models;
using RollPlayREST.Repositories;
using RollPlayREST.Services;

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
        public void Test_GetByUsername_ExistingUser_ReturnsUser()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var repository = new UserRepository(context);
            repository.Add(new User { Username = "frederik", PasswordHash = "hash1" });
            repository.Add(new User { Username = "maria", PasswordHash = "hash2" });

            // Act
            var user = repository.GetByUsername("maria");

            // Assert
            Assert.NotNull(user);
            Assert.Equal("maria", user.Username);
            Assert.Equal("hash2", user.PasswordHash);
        }

        [Fact]
        public void Test_GetByUsername_UnknownUser_ReturnsNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var repository = new UserRepository(context);
            repository.Add(new User { Username = "frederik", PasswordHash = "hash1" });

            // Act
            var user = repository.GetByUsername("kasper");

            // Assert
            Assert.Null(user);
        }

        [Fact]
        public void Test_Add_User_DuplicateUsername_ThrowsAndIsNotSaved()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var repository = new UserRepository(context);
            repository.Add(new User { Username = "frederik", PasswordHash = "hash1" });

            // Act & Assert
            Assert.ThrowsAny<ArgumentException>(
                () => repository.Add(new User { Username = "frederik", PasswordHash = "hash2" }));
            Assert.Single(context.Users);
        }

        [Fact]
        public void Test_HashPassword_DoesNotReturnPlainPassword()
        {
            // Arrange
            var passwordService = new PasswordService();

            // Act
            var hash = passwordService.HashPassword("hemmeligt123");

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(hash));
            Assert.NotEqual("hemmeligt123", hash);
            Assert.DoesNotContain("hemmeligt123", hash);
        }

        [Fact]
        public void Test_HashPassword_SamePasswordTwice_GivesDifferentHashes()
        {
            // Arrange
            var passwordService = new PasswordService();

            // Act
            var firstHash = passwordService.HashPassword("hemmeligt123");
            var secondHash = passwordService.HashPassword("hemmeligt123");

            // Assert
            Assert.NotEqual(firstHash, secondHash);
        }

        [Fact]
        public void Test_VerifyPassword_CorrectPassword_ReturnsTrue()
        {
            // Arrange
            var passwordService = new PasswordService();
            var hash = passwordService.HashPassword("hemmeligt123");

            // Act
            var isValid = passwordService.VerifyPassword(hash, "hemmeligt123");

            // Assert
            Assert.True(isValid);
        }

        [Fact]
        public void Test_VerifyPassword_WrongPassword_ReturnsFalse()
        {
            // Arrange
            var passwordService = new PasswordService();
            var hash = passwordService.HashPassword("hemmeligt123");

            // Act
            var isValid = passwordService.VerifyPassword(hash, "forkert123");

            // Assert
            Assert.False(isValid);
        }

        [Fact]
        public void Test_Register_NewUser_ReturnsCreatedWithoutPassword()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var controller = new AuthController(new UserRepository(context), new PasswordService(), CreateTokenService());
            var request = new RegisterRequest { Username = "frederik", Password = "hemmeligt123" };

            // Act
            var result = controller.Register(request);

            // Assert
            var created = Assert.IsType<CreatedResult>(result);
            var body = JsonSerializer.Serialize(created.Value);
            Assert.Contains("frederik", body);
            Assert.DoesNotContain("hemmeligt123", body);
            Assert.DoesNotContain(context.Users.Single().PasswordHash, body);
            Assert.Single(context.Users);
        }

        [Fact]
        public void Test_Register_NewUser_StoresHashedPassword()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var passwordService = new PasswordService();
            var controller = new AuthController(new UserRepository(context), passwordService, CreateTokenService());
            var request = new RegisterRequest { Username = "frederik", Password = "hemmeligt123" };

            // Act
            controller.Register(request);

            // Assert
            var storedUser = context.Users.Single();
            Assert.NotEqual("hemmeligt123", storedUser.PasswordHash);
            Assert.True(passwordService.VerifyPassword(storedUser.PasswordHash, "hemmeligt123"));
        }

        [Fact]
        public void Test_Register_TakenUsername_ReturnsBadRequestAndIsNotSaved()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var controller = new AuthController(new UserRepository(context), new PasswordService(), CreateTokenService());
            controller.Register(new RegisterRequest { Username = "frederik", Password = "hemmeligt123" });

            // Act
            var result = controller.Register(new RegisterRequest { Username = "frederik", Password = "andet456" });

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.False(string.IsNullOrWhiteSpace(badRequest.Value as string));
            Assert.Single(context.Users);
        }

        [Theory]
        [InlineData("", "hemmeligt123")]
        [InlineData("   ", "hemmeligt123")]
        [InlineData("frederik", "")]
        [InlineData("frederik", "   ")]
        [InlineData(null, "hemmeligt123")]
        [InlineData("frederik", null)]
        public void Test_Register_EmptyField_ReturnsBadRequestAndIsNotSaved(string? username, string? password)
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var controller = new AuthController(new UserRepository(context), new PasswordService(), CreateTokenService());
            var request = new RegisterRequest { Username = username!, Password = password! };

            // Act
            var result = controller.Register(request);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.False(string.IsNullOrWhiteSpace(badRequest.Value as string));
            Assert.Empty(context.Users);
        }

        [Fact]
        public void Test_Register_TooLongUsername_ReturnsBadRequestAndIsNotSaved()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var controller = new AuthController(new UserRepository(context), new PasswordService(), CreateTokenService());
            var request = new RegisterRequest
            {
                Username = new string('a', User.UsernameMaxLength + 1),
                Password = "hemmeligt123"
            };

            // Act
            var result = controller.Register(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Empty(context.Users);
        }

        [Fact]
        public void Test_Login_CorrectCredentials_ReturnsOkWithTokenForUser()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var controller = new AuthController(new UserRepository(context), new PasswordService(), CreateTokenService());
            controller.Register(new RegisterRequest { Username = "frederik", Password = "hemmeligt123" });

            // Act
            var result = controller.Login(new LoginRequest { Username = "frederik", Password = "hemmeligt123" });

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var body = JsonDocument.Parse(JsonSerializer.Serialize(ok.Value)).RootElement;
            string? token = body.GetProperty("Token").GetString();
            Assert.False(string.IsNullOrWhiteSpace(token));
            var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token);
            Assert.Contains(jwt.Claims, claim => claim.Value == "frederik");
        }

        [Fact]
        public void Test_Login_WrongPasswordAndUnknownUser_GiveSameUnauthorizedMessage()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new RollPlayDbContext(options);
            var controller = new AuthController(new UserRepository(context), new PasswordService(), CreateTokenService());
            controller.Register(new RegisterRequest { Username = "frederik", Password = "hemmeligt123" });

            // Act
            var wrongPassword = controller.Login(new LoginRequest { Username = "frederik", Password = "forkert123" });
            var unknownUser = controller.Login(new LoginRequest { Username = "ukendt", Password = "hemmeligt123" });

            // Assert: the same answer for both, so nobody can tell which usernames exist
            var wrongPasswordResult = Assert.IsType<UnauthorizedObjectResult>(wrongPassword);
            var unknownUserResult = Assert.IsType<UnauthorizedObjectResult>(unknownUser);
            Assert.Equal("Forkert brugernavn eller adgangskode", wrongPasswordResult.Value);
            Assert.Equal(wrongPasswordResult.Value, unknownUserResult.Value);
        }

        // Login needs a token service; tests use a fixed key of at least 32 characters (HS256 needs 256 bits)
        private static TokenService CreateTokenService()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "test-key-that-is-at-least-32-characters-long",
                    ["Jwt:Issuer"] = "RollPlayREST-test",
                    ["Jwt:Audience"] = "RollPlayREST-test"
                })
                .Build();
            return new TokenService(configuration);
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
