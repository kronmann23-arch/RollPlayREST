using RollPlayREST.Datas;
using RollPlayREST.Models;

namespace RollPlayREST.Repositories
{
    public class DiceRollRepository : IRepository<DiceRoll>
    {
        private readonly RollPlayDbContext _context;
        public DiceRollRepository(RollPlayDbContext context)
        {
            _context = context;
        }
        public DiceRoll Get(int id)
        {
            throw new NotImplementedException();
        }
        public IEnumerable<DiceRoll> GetAll()
        {
            throw new NotImplementedException();
        }
        public DiceRoll Add(DiceRoll diceRoll)
        {
            _context.DiceRolls.Add(diceRoll);
            _context.SaveChanges();
            return diceRoll;
        }
        public DiceRoll Update(int id, DiceRoll o)
        {
            throw new NotImplementedException();
        }
        public DiceRoll Remove(int id)
        {
            throw new NotImplementedException();
        }

    }
}
