namespace BluffMasters.Application.Models
{
    public class AuthResponse
    {
        public string? Token { get; set; }
        public string? Username { get; set; }
        public bool IsAuthenticated { get; set; } = false;
    }
}
