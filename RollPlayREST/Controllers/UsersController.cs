using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace RollPlayREST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly ICompletedGameRepository _completedGames;

        public UsersController(IUserRepository userRepository, ICompletedGameRepository completedGames)
        {
            _userRepository = userRepository;
            _completedGames = completedGames;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<object>> Get()
        {
            int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out int callerId);

            var users = _userRepository.GetAll()
                .Where(u => u.Id != callerId)
                .OrderBy(u => u.Username)
                .Select(u => new { u.Id, u.Username })
                .ToList();

            return Ok(users);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize]
        [HttpGet("{username}/history")]
        public ActionResult<IEnumerable<GameHistoryEntry>> GetHistory(string username)
        {
            if (_userRepository.GetByUsername(username) is not User user)
            {
                return NotFound();
            }

            var history = _completedGames.GetForUser(user.Id).Select(GameHistoryEntry.From).ToList();
            return Ok(history);
        }
    }
}
