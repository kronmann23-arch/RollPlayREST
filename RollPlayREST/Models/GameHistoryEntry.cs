namespace RollPlayREST.Models
{
    public class GameHistoryEntry
    {
        public int GameId { get; set; }
        public DateTime CompletedAt { get; set; }
        public string? Winner { get; set; }
        public List<PlayerResult> Players { get; set; } = new();

        public static GameHistoryEntry From(CompletedGame game)
        {
            return new GameHistoryEntry
            {
                GameId = game.DiceGameId,
                CompletedAt = DateTime.SpecifyKind(game.CompletedAt, DateTimeKind.Utc),
                Winner = game.Winner?.Username,
                Players = game.Results
                    .OrderBy(r => r.PlayerNumber)
                    .Select(r => new PlayerResult { Username = r.User.Username, PlayerNumber = r.PlayerNumber, Score = r.Score })
                    .ToList()
            };
        }
    }

    public class PlayerResult
    {
        public string Username { get; set; } = string.Empty;
        public int PlayerNumber { get; set; }
        public int Score { get; set; }
    }
}
