using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RollPlayREST.Models
{
    public class DiceGame
    {
        public const int MaxPlayers = 4;

        public int Id { get; set; }
        public List<User> Players { get; set; } = new();

        [JsonIgnore]
        public List<GamePlayer> GamePlayers { get; set; } = new();
        public List<Dice> NumberOfDice { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? StoppedAt { get; set; }

        [NotMapped]
        public List<int> PlayerIds { get; set; } = new();
    }
}
