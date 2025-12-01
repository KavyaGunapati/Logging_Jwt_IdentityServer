using DataAccess.Context;
using Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs;

namespace LoggingFiles.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authManager;
        private readonly ILogger<AuthController> _logger;
        public AuthController(AppDbContext context, IAuthService authManager, ILogger<AuthController> logger)
        {
            _authManager = authManager;
            _logger = logger;
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Register registerDto)
        {
            _logger.LogInformation("API Hit: POST /auth/register");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            var result = await _authManager.RegisterAsync(registerDto);
            if (!result.Success)
            {
                _logger.LogWarning("Register failed: {Message}", result.Message);
                return BadRequest(result);
            }

            _logger.LogInformation("Register API success for {Email}", registerDto.Email);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login loginDto)
        {
            _logger.LogInformation("API Hit: POST /auth/login for email {Email}", loginDto.Email);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authManager.LoginAsync(loginDto);
            if (!result.Success)
            {
                _logger.LogWarning("Login API failed for {Email}", loginDto.Email);
                return Unauthorized(result);
            }

            _logger.LogInformation("Login API success for {Email}", loginDto.Email);

            return Ok(result);
        }
        [HttpPost("signout/{userId}")]
        [Authorize]
        public async Task<IActionResult> SignOut(string userId)
        {
            var result = await _authManager.SignOut(userId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshRequest request)
        {
            var result = await _authManager.RefreshTokenAsync(request.RefreshToken);
            return result.Success ? Ok(result) : BadRequest(result);

        }
    }
}
