using System.ComponentModel.DataAnnotations;

namespace RollPlayREST.Models
{
    public class DiceGame
    {
        public const string TargetScore = "target-score";
        public const string RoundLimit = "round-limit";
        public const int DefaultTargetScore = 50;
        public const int EndConditionMaxLength = 20;

        public static readonly string[] EndConditions = { TargetScore, RoundLimit };

        public int Id { get; set; }
        public List<User> Players { get; set; } 
        public List<Dice> NumberOfDice { get; set; } 
        public int CurrentplayerId { get; set; }
        public DateTime CreatedAt { get; set; }

        [Required]
        [MaxLength(EndConditionMaxLength)]
        public string EndCondition { get; set; } = TargetScore;

        public int EndConditionValue { get; set; } = DefaultTargetScore;
    }
}
