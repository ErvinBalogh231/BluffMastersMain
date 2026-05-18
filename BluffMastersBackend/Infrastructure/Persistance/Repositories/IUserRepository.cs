using BluffMasters.Application.Models;

namespace BluffMasters.Infrastructure.Persistance.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<bool> ValidateUser(Credentials credentials);
        Task<bool> CreateUserAsync(User user);
        Task<bool> UserExistsAsync(RegistrationData registrationData);
    }
}