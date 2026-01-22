namespace LogApp.Api.Models.DTOs
{
    public class LoginRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }


        // public string Username { get; set; }
        // public string Password { get; set; }
    }
}
