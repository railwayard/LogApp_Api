namespace LogApp.Api.Models.DTOs
{
    public class AuthResponse
    {
        public required string Token { get; set; }
        public required string Role { get; set; }

    }
}
