namespace RollPlayREST.Models
{
    // What the client sends to POST api/Auth/login
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
