using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        private readonly ICompletedGameRepository _completedGames;
        public DiceGameController(IRepository<DiceGame> repository, IUserRepository userRepository, ICompletedGameRepository completedGames)
        {
            _repository = repository;
            _userRepository = userRepository;
            _completedGames = completedGames;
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

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [Authorize]
        [HttpPost("{id}/result")]
        public IActionResult PostResult(int id, [FromBody] GameResultRequest request)
        {
            if (_repository.Get(id) is not DiceGame game)
            {
                return NotFound();
            }

            int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out int callerId);
            if (!game.Players.Any(p => p.Id == callerId))
            {
                return Forbid();
            }

            if (_completedGames.ExistsForGame(id))
            {
                return Conflict("Resultatet for spillet er allerede gemt.");
            }

            var userIdByPlayerNumber = game.GamePlayers.ToDictionary(gp => gp.PlayerNumber, gp => gp.UserId);
            var scores = request.Scores;
            if (scores.Count != userIdByPlayerNumber.Count
                || scores.Select(s => s.PlayerNumber).Distinct().Count() != scores.Count
                || scores.Any(s => !userIdByPlayerNumber.ContainsKey(s.PlayerNumber) || s.Score < 0))
            {
                return BadRequest("Der skal være én score for hver spiller i spillet.");
            }

            int highestScore = scores.Max(s => s.Score);
            var leaders = scores.Where(s => s.Score == highestScore).ToList();
            var completedGame = new CompletedGame
            {
                DiceGameId = id,
                CompletedAt = DateTime.UtcNow,
                WinnerUserId = leaders.Count == 1 ? userIdByPlayerNumber[leaders[0].PlayerNumber] : null,
                Results = scores.Select(s => new GameParticipantResult
                {
                    UserId = userIdByPlayerNumber[s.PlayerNumber],
                    PlayerNumber = s.PlayerNumber,
                    Score = s.Score
                }).ToList()
            };

            try
            {
                _completedGames.Add(completedGame);
            }
            catch (DbUpdateException)
            {
                return Conflict("Resultatet for spillet er allerede gemt.");
            }

            completedGame.Winner = game.Players.FirstOrDefault(p => p.Id == completedGame.WinnerUserId);
            completedGame.Results.ForEach(r => r.User = game.Players.First(p => p.Id == r.UserId));
            return Created($"api/Users/{game.Players.First(p => p.Id == callerId).Username}/history", GameHistoryEntry.From(completedGame));
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [Authorize]
        [HttpPost("{id}/stop")]
        public ActionResult<DiceGame> Stop(int id)
        {
            if (_repository.Get(id) is not DiceGame game)
            {
                return NotFound();
            }

            int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out int callerId);
            if (game.GamePlayers.FirstOrDefault(gp => gp.PlayerNumber == 1)?.UserId != callerId)
            {
                return Forbid();
            }

            if (game.StoppedAt != null)
            {
                return Conflict("Spillet er allerede stoppet.");
            }

            game.StoppedAt = DateTime.UtcNow;
            return Ok(_repository.Update(id, game));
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
