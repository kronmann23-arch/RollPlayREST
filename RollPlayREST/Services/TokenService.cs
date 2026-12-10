using System.Collections.Concurrent;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using RollPlayREST.Models;

namespace RollPlayREST.Services
{
    // Issues JWTs signed with the same Jwt settings that Program.cs uses to validate them
    public class TokenService
    {
        private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(2);

        private readonly string _issuer;
        private readonly string _audience;
        private readonly SymmetricSecurityKey _key;
        private readonly ConcurrentDictionary<string, DateTime> _revokedTokens = new();

        public TokenService(IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("Jwt");
            _issuer = jwtSettings["Issuer"]!;
            _audience = jwtSettings["Audience"]!;
            _key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings["Key"]!));
        }

        public string CreateToken(User user)
        {
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                    // A unique id per token, so logout can revoke exactly this token
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Issuer = _issuer,
                Audience = _audience,
                Expires = DateTime.UtcNow.Add(TokenLifetime),
                SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256)
            };

            return new JsonWebTokenHandler().CreateToken(descriptor);
        }

        // Logged-out token ids, kept until the token would have expired anyway. In memory only:
        // an API restart forgets them, so a logged-out token works again until it expires (at most 2 hours).
        public void Revoke(string tokenId, DateTime expiresUtc)
        {
            RemoveExpiredRevocations();
            _revokedTokens[tokenId] = expiresUtc;
        }

        public bool IsRevoked(string tokenId)
        {
            return _revokedTokens.TryGetValue(tokenId, out var expiresUtc) && expiresUtc > DateTime.UtcNow;
        }

        private void RemoveExpiredRevocations()
        {
            foreach (var (tokenId, expiresUtc) in _revokedTokens)
            {
                if (expiresUtc <= DateTime.UtcNow)
                {
                    _revokedTokens.TryRemove(tokenId, out _);
                }
            }
        }
    }
}
