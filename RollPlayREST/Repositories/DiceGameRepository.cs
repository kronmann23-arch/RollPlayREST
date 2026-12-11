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
            var game = WithPlayersAndDice().FirstOrDefault(g => g.Id == id);
            if (game != null)
            {
                SortPlayers(game);
            }
            return game;
        }
        public IEnumerable<DiceGame> GetAll()
        {
            var games = WithPlayersAndDice().ToList();
            games.ForEach(SortPlayers);
            return games;
        }
        public DiceGame Add(DiceGame o)
        {
            _context.DiceGame.Add(o);
            _context.ChangeTracker.DetectChanges();

            foreach (var gamePlayer in o.GamePlayers)
            {
                var userId = _context.Entry(gamePlayer).Property(gp => gp.UserId).CurrentValue;
                gamePlayer.PlayerNumber = 1 + o.Players.FindIndex(
                    p => Equals(_context.Entry(p).Property(u => u.Id).CurrentValue, userId));
            }

            _context.SaveChanges();
            return o;
        }

        private IQueryable<DiceGame> WithPlayersAndDice()
        {
            return _context.DiceGame
                .Include(g => g.Players)
                .Include(g => g.GamePlayers)
                .Include(g => g.NumberOfDice);
        }

        private static void SortPlayers(DiceGame game)
        {
            var playerNumbers = game.GamePlayers.ToDictionary(gp => gp.UserId, gp => gp.PlayerNumber);
            game.Players = game.Players.OrderBy(p => playerNumbers[p.Id]).ToList();
        }
        public DiceGame Update(int id, DiceGame o)
        {
            var game = Get(id) ?? throw new ArgumentException($"DiceGame with id {id} was not found");
            game.StoppedAt = o.StoppedAt;
            _context.SaveChanges();
            return game;
        }
        public DiceGame Remove(int id)
        {
            throw new NotImplementedException();
        }
    
    }
}
