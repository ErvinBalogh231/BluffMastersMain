using BluffMasters.Application.Models;
using BluffMasters.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BluffMasters.Infrastructure.Persistance.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public UserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> ValidateUser(Credentials credentials)
        {
            if (credentials == null || credentials.Username == null || credentials.Password == null) return false;

            string passwordHash = PasswordHasherService.HashPassword(credentials.Password);
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Username == credentials.Username && u.Password == passwordHash);
            return user != null;
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            try
            {
                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UserExistsAsync(RegistrationData registrationData)
        {
            return await _dbContext.Users
                .AnyAsync(u => u.Username == registrationData.Username || u.Email == registrationData.Email);
        }
    }
}
