namespace RollPlayREST.Models
{
    // What the client sends to POST api/Auth/register; never stored as it is
    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
