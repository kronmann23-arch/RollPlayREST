using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RollPlayREST.Models;
using RollPlayREST.Repositories;

namespace RollPlayREST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiceRollController : ControllerBase
    {
        private readonly IRepository<DiceRoll> _diceRollRepository;
        private readonly IRepository<DiceGame> _diceGameRepository;
        public DiceRollController(IRepository<DiceRoll> diceRollRepository, IRepository<DiceGame> diceGameRepository)
        {
            _diceRollRepository = diceRollRepository;
            _diceGameRepository = diceGameRepository;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet]
        public ActionResult<IEnumerable<DiceRoll>> Get()
        {
            IEnumerable<DiceRoll> diceRolls = _diceRollRepository.GetAll();
            if (diceRolls == null || diceRolls.Count() == 0)
            {
                return NoContent();
            }
            return Ok(diceRolls);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [HttpPost]
        public ActionResult<DiceRoll> Post([FromBody] DiceRoll value)
        {
            if (_diceGameRepository.Get(value.DiceGameId) is not DiceGame game)
            {
                return BadRequest("Spillet findes ikke.");
            }

            if (game.StoppedAt != null)
            {
                return BadRequest("Spillet er stoppet.");
            }

            int playerCount = game.Players.Count > 0 ? game.Players.Count : 2;
            if (value.PlayerNumber < 1 || value.PlayerNumber > playerCount)
            {
                return BadRequest($"Spillernummeret skal være mellem 1 og {playerCount}.");
            }

            int maxSides = game.NumberOfDice.Count > 0 ? game.NumberOfDice.Max(d => d.Sides) : 0;
            if (value.Value < 1 || value.Value > maxSides)
            {
                return BadRequest($"Et kast skal være mellem 1 og {maxSides}.");
            }

            try
            {
                _diceRollRepository.Add(value);

                return Created($"api/DiceRoll/{value.Id}", value);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
