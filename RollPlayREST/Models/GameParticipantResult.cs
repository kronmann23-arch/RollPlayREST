namespace RollPlayREST.Models
{
    public class GameParticipantResult
    {
        public int Id { get; set; }
        public int CompletedGameId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int PlayerNumber { get; set; }
        public int Score { get; set; }
    }
}
