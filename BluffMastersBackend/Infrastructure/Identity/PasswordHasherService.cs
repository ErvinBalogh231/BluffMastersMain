using System.Security.Cryptography;
using System.Text;

namespace BluffMasters.Infrastructure.Identity
{
    public static class PasswordHasherService
    {
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var byteValue = Encoding.UTF8.GetBytes(password);
            var byteHash = sha256.ComputeHash(byteValue);
            return Convert.ToBase64String(byteHash);
        }
    }
}
