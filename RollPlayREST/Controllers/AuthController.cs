using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        private readonly IUserRepository _userRepository;
        private readonly PasswordService _passwordService;

        public AuthController(IUserRepository userRepository, PasswordService passwordService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
        }

        // POST api/Auth/register
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Brugernavn og adgangskode skal udfyldes.");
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
    }
}
