using Microsoft.AspNetCore.Identity;
using RollPlayREST.Models;

namespace RollPlayREST.Services
{
    // Hashes and checks passwords with ASP.NET Core's PasswordHasher (PBKDF2 with a random salt per hash)
    public class PasswordService
    {
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public string HashPassword(string password)
        {
            return _hasher.HashPassword(new User(), password);
        }

        public bool VerifyPassword(string hash, string password)
        {
            PasswordVerificationResult result = _hasher.VerifyHashedPassword(new User(), hash, password);
            return result != PasswordVerificationResult.Failed;
        }
    }
}
