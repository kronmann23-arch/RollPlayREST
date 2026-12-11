using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using RollPlayREST.Models;
using RollPlayREST.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RollPlayREST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiceGameController : ControllerBase
    {
        private readonly IRepository<DiceGame> _repository;
        private readonly IUserRepository _userRepository;
        public DiceGameController(IRepository<DiceGame> repository, IUserRepository userRepository)
        {
            _repository = repository;
            _userRepository = userRepository;
        }
        // GET: api/<DiceGameController>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public ActionResult<IEnumerable<DiceGame>> Get()
        {
            IEnumerable<DiceGame> games = _repository.GetAll();
            if (!games.Any())
            {
                return NoContent();
            }
            return Ok(games);
        }

        // GET api/<DiceGameController>/5
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public ActionResult<DiceGame> Get(int id)
        {
            DiceGame? game = _repository.Get(id);
            if (game == null)
            {
                return NotFound($"DiceGame with id {id} was not found");
            }
            return Ok(game);
        }

        // POST api/<DiceGameController>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]
        [HttpPost]
        public ActionResult<DiceGame> Post([FromBody] DiceGame value)
        {
            if (!int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out int creatorId)
                || _userRepository.Get(creatorId) is not User creator)
            {
                return Unauthorized("Du skal være logget ind for at oprette et spil.");
            }

            var otherPlayerIds = value.PlayerIds.Distinct().Where(id => id != creator.Id).ToList();
            if (otherPlayerIds.Count == 0)
            {
                return BadRequest("Tilføj mindst én anden spiller til spillet.");
            }
            if (otherPlayerIds.Count + 1 > DiceGame.MaxPlayers)
            {
                return BadRequest($"Et spil kan højst have {DiceGame.MaxPlayers} spillere.");
            }

            var players = new List<User> { creator };
            foreach (int playerId in otherPlayerIds)
            {
                if (_userRepository.Get(playerId) is not User player)
                {
                    return BadRequest("En af de valgte spillere findes ikke.");
                }
                players.Add(player);
            }
            value.Players = players;

            try
            {
                _repository.Add(value);
               
                return Created($"api/DiceGame/{value.Id}", value);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);

                
            }
        }

        // PUT api/<DiceGameController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<DiceGameController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
