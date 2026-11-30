namespace RollPlayREST.Models
{
    public class DiceRoll
    {
        public int Id { get; set; }
        public int DiceGameId { get; set; }
        public int PlayerNumber { get; set; }
        public int Value { get; set; }
        public DateTime RolledAt { get; set; } = DateTime.UtcNow;
    } 
}
