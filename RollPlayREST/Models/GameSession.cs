namespace RollPlayREST.Models
{
    public class GameSession
    {
        public int Id { get; set; }
        public int Player1Score { get; set; }
        public int Player2Score { get; set; }
        public int CurrentTurn { get; set; }
        public List<DiceRoll>? Rolls { get; set; }

        public bool IsFinished { get; set; } 
        public int? Winner { get; set; } 

    }
}
