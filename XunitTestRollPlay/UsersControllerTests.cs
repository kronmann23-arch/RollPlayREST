using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RollPlayREST.Controllers;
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
            var controller = new UsersController(new UserRepository(context));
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
    }
}
