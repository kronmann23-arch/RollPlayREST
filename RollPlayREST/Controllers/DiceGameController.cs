using Microsoft.AspNetCore.Mvc;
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
        public DiceGameController(IRepository<DiceGame> repository)
        {
            _repository = repository;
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

        [HttpPost]
        public ActionResult<DiceGame> Post([FromBody] DiceGame value)
        {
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
