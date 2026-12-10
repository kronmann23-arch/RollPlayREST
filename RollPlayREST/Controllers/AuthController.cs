using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using RollPlayREST.Models;
using RollPlayREST.Repositories;
using RollPlayREST.Services;

namespace RollPlayREST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private const string UsernameTakenMessage = "Brugernavnet er allerede taget.";
        private const string EmptyFieldsMessage = "Brugernavn og adgangskode skal udfyldes.";
        // The same message for an unknown user and a wrong password, so nobody can tell which usernames exist
        private const string WrongCredentialsMessage = "Forkert brugernavn eller adgangskode";

        private readonly IUserRepository _userRepository;
        private readonly PasswordService _passwordService;
        private readonly TokenService _tokenService;

        public AuthController(IUserRepository userRepository, PasswordService passwordService, TokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _tokenService = tokenService;
        }

        // POST api/Auth/register
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(EmptyFieldsMessage);
            }

            string username = request.Username.Trim();
            if (username.Length > Models.User.UsernameMaxLength)
            {
                return BadRequest($"Brugernavnet må højst være {Models.User.UsernameMaxLength} tegn.");
            }

            var user = new Models.User
            {
                Username = username,
                PasswordHash = _passwordService.HashPassword(request.Password)
            };

            try
            {
                _userRepository.Add(user);
            }
            catch (ArgumentException)
            {
                return BadRequest(UsernameTakenMessage);
            }
            catch (DbUpdateException)
            {
                // The unique index caught a registration with the same name at the same moment
                return BadRequest(UsernameTakenMessage);
            }

            return Created((string?)null, new
            {
                user.Id,
                user.Username,
                Message = "Din profil er oprettet."
            });
        }

        // POST api/Auth/login
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(EmptyFieldsMessage);
            }

            var user = _userRepository.GetByUsername(request.Username.Trim());
            if (user == null || !_passwordService.VerifyPassword(user.PasswordHash, request.Password))
            {
                return Unauthorized(WrongCredentialsMessage);
            }

            return Ok(new
            {
                Token = _tokenService.CreateToken(user),
                user.Username
            });
        }

        // POST api/Auth/logout (send the token as "Authorization: Bearer <token>")
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            string? tokenId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            // Tokens issued before logout existed have no id; the frontend forgets them, which is all we can do
            if (tokenId != null)
            {
                _tokenService.Revoke(tokenId, GetExpiry());
            }

            return NoContent();
        }

        private DateTime GetExpiry()
        {
            string? exp = User.FindFirstValue(JwtRegisteredClaimNames.Exp);
            return long.TryParse(exp, out long seconds)
                ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime
                : DateTime.UtcNow.AddHours(2);
        }
    }
}
