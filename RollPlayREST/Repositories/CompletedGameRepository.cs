using Microsoft.EntityFrameworkCore;
using RollPlayREST.Datas;
using RollPlayREST.Models;

namespace RollPlayREST.Repositories
{
    public class CompletedGameRepository : ICompletedGameRepository
    {
        private readonly RollPlayDbContext _context;

        public CompletedGameRepository(RollPlayDbContext context)
        {
            _context = context;
        }

        public CompletedGame Add(CompletedGame game)
        {
            _context.CompletedGames.Add(game);
            _context.SaveChanges();
            return game;
        }

        public bool ExistsForGame(int diceGameId)
        {
            return _context.CompletedGames.Any(c => c.DiceGameId == diceGameId);
        }

        public IEnumerable<CompletedGame> GetForUser(int userId)
        {
            return _context.CompletedGames
                .Include(c => c.Winner)
                .Include(c => c.Results).ThenInclude(r => r.User)
                .Where(c => c.Results.Any(r => r.UserId == userId))
                .OrderByDescending(c => c.CompletedAt)
                .ToList();
        }
    }
}
