using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace RollPlayREST.Models
{
    [Index(nameof(Username), IsUnique = true)]
    public class User
    {
        public const int UsernameMaxLength = 50;

        public int Id { get; set; }

        [Required]
        [MaxLength(UsernameMaxLength)]
        public string Username { get; set; } = string.Empty;

        // Hashed with PasswordHasher<User>; the plain password is never stored
        [Required]
        [JsonIgnore]
        public string PasswordHash { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"Id: {Id} Username: {Username}";
        }
    }
}
