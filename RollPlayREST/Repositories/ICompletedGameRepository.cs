using RollPlayREST.Models;

namespace RollPlayREST.Repositories
{
    public interface ICompletedGameRepository
    {
        CompletedGame Add(CompletedGame game);
        bool ExistsForGame(int diceGameId);
        IEnumerable<CompletedGame> GetForUser(int userId);
    }
}
