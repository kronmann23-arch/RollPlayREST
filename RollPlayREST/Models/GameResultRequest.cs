namespace RollPlayREST.Models
{
    public class GameResultRequest
    {
        public List<PlayerScore> Scores { get; set; } = new();
    }

    public class PlayerScore
    {
        public int PlayerNumber { get; set; }
        public int Score { get; set; }
    }
}
