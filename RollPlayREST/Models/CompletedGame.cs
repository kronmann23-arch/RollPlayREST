namespace RollPlayREST.Models
{
    public class CompletedGame
    {
        public int Id { get; set; }
        public int DiceGameId { get; set; }
        public DateTime CompletedAt { get; set; }
        public int? WinnerUserId { get; set; }
        public User? Winner { get; set; }
        public List<GameParticipantResult> Results { get; set; } = new();
    }
}
