using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using RollPlayREST.Controllers;
using RollPlayREST.Models;
using RollPlayREST.Repositories;
using RollPlayREST.Services;

namespace XunitTestRollPlay
{
    public class AuthControllerTests
    {
        [Fact]
        public void Test_Register_NewUser_ReturnsCreatedWithoutPassword()
        {
            // Arrange
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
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
            using var context = TestDb.CreateContext();
            var controller = new AuthController(new UserRepository(context), new PasswordService(), CreateTokenService());
            controller.Register(new RegisterRequest { Username = "frederik", Password = "hemmeligt123" });
            // Act
            var wrongPassword = controller.Login(new LoginRequest { Username = "frederik", Password = "forkert123" });
            var unknownUser = controller.Login(new LoginRequest { Username = "ukendt", Password = "hemmeligt123" });
            // Assert
            var wrongPasswordResult = Assert.IsType<UnauthorizedObjectResult>(wrongPassword);
            var unknownUserResult = Assert.IsType<UnauthorizedObjectResult>(unknownUser);
            Assert.Equal("Forkert brugernavn eller adgangskode", wrongPasswordResult.Value);
            Assert.Equal(wrongPasswordResult.Value, unknownUserResult.Value);
        }

        [Fact]
        public void Test_Logout_LoggedInUser_RevokesTheirToken()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var tokenService = CreateTokenService();
            var controller = new AuthController(new UserRepository(context), new PasswordService(), tokenService);
            controller.Register(new RegisterRequest { Username = "frederik", Password = "hemmeligt123" });
            var token = LogInAs(controller, "frederik", "hemmeligt123");
            // Act
            var result = controller.Logout();
            // Assert
            Assert.IsType<NoContentResult>(result);
            Assert.True(tokenService.IsRevoked(token.Id));
        }

        [Fact]
        public void Test_Login_AfterLogout_GivesNewTokenThatIsNotRevoked()
        {
            // Arrange
            using var context = TestDb.CreateContext();
            var tokenService = CreateTokenService();
            var controller = new AuthController(new UserRepository(context), new PasswordService(), tokenService);
            controller.Register(new RegisterRequest { Username = "frederik", Password = "hemmeligt123" });
            var oldToken = LogInAs(controller, "frederik", "hemmeligt123");
            controller.Logout();
            // Act
            var newToken = LogInAs(controller, "frederik", "hemmeligt123");
            // Assert
            Assert.NotEqual(oldToken.Id, newToken.Id);
            Assert.False(tokenService.IsRevoked(newToken.Id));
        }

        private static JsonWebToken LogInAs(AuthController controller, string username, string password)
        {
            var ok = Assert.IsType<OkObjectResult>(controller.Login(new LoginRequest { Username = username, Password = password }));
            var body = JsonDocument.Parse(JsonSerializer.Serialize(ok.Value)).RootElement;
            var token = new JsonWebTokenHandler().ReadJsonWebToken(body.GetProperty("Token").GetString());
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(token.Claims, "Bearer")) }
            };
            return token;
        }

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
    }
}
