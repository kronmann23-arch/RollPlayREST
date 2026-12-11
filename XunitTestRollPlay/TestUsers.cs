using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using RollPlayREST.Datas;
using RollPlayREST.Models;

namespace XunitTestRollPlay
{
    internal static class TestUsers
    {
        public static User Add(RollPlayDbContext context, string username)
        {
            var user = new User { Username = username, PasswordHash = $"hash-of-{username}" };
            context.Users.Add(user);
            context.SaveChanges();
            return user;
        }

        public static void LogIn(ControllerBase controller, User user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username)
            };
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")) }
            };
        }
    }
}
