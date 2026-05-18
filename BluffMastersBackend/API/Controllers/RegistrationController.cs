using BluffMasters.API.DTOs;
using BluffMasters.Application.Models;
using BluffMasters.Infrastructure.Identity;
using BluffMasters.Infrastructure.Persistance.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BluffMasters.API.Controllers
{
    [ApiController]
    [Route("api")]
    public class RegistrationController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly ILogger<RegistrationController> _log;

        public RegistrationController(
            IConfiguration configuration, 
            IUserRepository userRepository, 
            IJwtService jwtService, 
            ILogger<RegistrationController> log)
        {
            _configuration = configuration;
            _userRepository = userRepository;
            _jwtService = jwtService;
            _log = log;
        }

        [HttpPost("registration")]
        public async Task<IActionResult> Registration([FromBody] RegistrationData registrationData)
        {
            _log.LogInformation($"Registration attempt for user with username: [{registrationData.Username}], email: [{registrationData.Email}]");

            // Validation
            if (string.IsNullOrEmpty(registrationData.Username) || 
                string.IsNullOrEmpty(registrationData.Password) || 
                string.IsNullOrEmpty(registrationData.Email))
            {
                return BadRequest(new { message = "Username, password, and email are required" });
            }

            // Check if user already exists
            if (await _userRepository.UserExistsAsync(registrationData))
            {
                _log.LogWarning($"Registration failed - user already exists: [{registrationData.Username}], email: [{registrationData.Email}]");
                return BadRequest(new { message = "User with this username or email already exists" });
            }

            var newUser = new User
            {
                Username = registrationData.Username,
                FirstName = registrationData.FirstName,
                LastName = registrationData.LastName,
                Email = registrationData.Email,
                AvatarUrl = registrationData.AvatarUrl ?? "/avatars/unknown.png",
                AccountBalance = _configuration.GetValue<int>("InitialSettings:AccountBalance"),
                Password = PasswordHasherService.HashPassword(registrationData.Password)
            };

            bool userCreated = await _userRepository.CreateUserAsync(newUser);

            if (!userCreated)
            {
                _log.LogError($"Failed to create user: [{registrationData.Username}]");
                return StatusCode(500, new { message = "Failed to create user" });
            }

            _log.LogInformation($"User successfully registered: [{registrationData.Username}]");

            var token = _jwtService.GenerateToken(registrationData.Username);

            return Ok(new AuthResponse
            {
                Token = token,
                Username = registrationData.Username,
                IsAuthenticated = true
            });
        }
    }
}
