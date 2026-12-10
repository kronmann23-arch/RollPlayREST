using RollPlayREST.Services;

namespace XunitTestRollPlay
{
    public class PasswordServiceTests
    {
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
    }
}
