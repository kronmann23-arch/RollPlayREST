using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using RollPlayREST.Repositories;

namespace RollPlayREST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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
    }
}
