namespace BluffMasters.Infrastructure.Identity
{
    public interface IJwtService
    {
        string GenerateToken(string username);
        string GetUsernameFromToken(string token);
        bool ValidateToken(string token);
    }
}
