using BluffMasters.API.DTOs;
using BluffMasters.Application.Models;
using BluffMasters.Infrastructure.Identity;
using BluffMasters.Infrastructure.Persistance.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BluffMasters.API.Controllers
{

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<AuthController> _log;

        public AuthController(IJwtService jwtService, IUserRepository userRepository, ILogger<AuthController> log)
        {
            _jwtService = jwtService;
            _userRepository = userRepository;
            _log = log;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Credentials userCredentials)
        {
            _log.LogInformation($"Login attempt for user with username: [{userCredentials.Username}], password: [{userCredentials.Password}]");

            bool isValidUser = await _userRepository.ValidateUser(userCredentials);

            if (!isValidUser)
                return Unauthorized(new { message = "Invalid credentials" });

            // Generate token
            var token = _jwtService.GenerateToken(userCredentials.Username);

            // Return token and user info
            return Ok(new AuthResponse
            {
                Token = token,
                Username = userCredentials.Username,
                IsAuthenticated = true
            });
        }

        [Authorize]
        [HttpGet("verify")]
        public IActionResult Verify()
        {
            // If the request reaches here, the token is valid
            return Ok(true);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var username = User.Identity?.Name;

            if (string.IsNullOrEmpty(username))
                return Unauthorized(new { message = "Invalid token" });

            var user = await _userRepository.GetByUsernameAsync(username);

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(new UserInfoResponse
            {
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                AccountBalance = user.AccountBalance
            });
        }
    }
}