using System.ComponentModel.DataAnnotations.Schema;

namespace RollPlayREST.Models
{
    public class DiceGame
    {
        public int Id { get; set; }
        public List<User> Players { get; set; } = new();
        public List<Dice> NumberOfDice { get; set; } = new();
        public DateTime CreatedAt { get; set; }

        [NotMapped]
        public List<int> PlayerIds { get; set; } = new();
    }
}
