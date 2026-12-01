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
        public DiceRollController(IRepository<DiceRoll> diceRollRepository)
        {
            _diceRollRepository = diceRollRepository;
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
