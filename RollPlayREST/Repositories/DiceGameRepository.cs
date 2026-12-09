using Microsoft.EntityFrameworkCore;
using RollPlayREST.Datas;
using RollPlayREST.Models;

namespace RollPlayREST.Repositories
{
    public class DiceGameRepository:IRepository<DiceGame>
    {
       private readonly RollPlayDbContext _context;
        public DiceGameRepository(RollPlayDbContext context)
        {
            _context = context;
        }
        public DiceGame? Get(int id)
        {
            return _context.DiceGame
                .Include(g => g.Players)
                .Include(g => g.NumberOfDice)
                .FirstOrDefault(g => g.Id == id);
        }
        public IEnumerable<DiceGame> GetAll()
        {
            return _context.DiceGame
                .Include(g => g.Players)
                .Include(g => g.NumberOfDice)
                .ToList();
        }
        public DiceGame Add(DiceGame o)
        {
            if (!DiceGame.EndConditions.Contains(o.EndCondition))
            {
                throw new ArgumentException($"EndCondition must be one of: {string.Join(", ", DiceGame.EndConditions)}");
            }

            if (o.EndConditionValue < 1)
            {
                throw new ArgumentException("EndConditionValue must be at least 1");
            }

            _context.DiceGame.Add(o);
            _context.SaveChanges();
            return o;
        }
        public DiceGame Update(int id, DiceGame o)
        {
            throw new NotImplementedException();
        }
        public DiceGame Remove(int id)
        {
            throw new NotImplementedException();
        }
    
    }
}
