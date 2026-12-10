using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace XunitTestRollPlay
{
    public class UserRepositoryTests
    {
        [Fact]
        public void Test_GetByUsername_ExistingUser_ReturnsUser()
        {
            // Arrange
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
            var repository = new UserRepository(context);
            repository.Add(new User { Username = "frederik", PasswordHash = "hash1" });

            // Act & Assert
            Assert.ThrowsAny<ArgumentException>(
                () => repository.Add(new User { Username = "frederik", PasswordHash = "hash2" }));
            Assert.Single(context.Users);
        }
    }
}
