using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Extensions;
using StudentManagement.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IJwtService jwtService, IConfiguration config, ILogger<AuthController> logger)
        {
            _jwtService = jwtService;
            _config = config;
            _logger = logger;
        }

        /// <summary>
        /// Generates a JWT token for API access. Use username: admin, password: Admin@123
        /// </summary>
        [HttpPost("token")]
        [ProducesResponseType(typeof(ApiResponse<TokenResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public IActionResult GetToken([FromBody] LoginRequest request)
        {
            // Hardcoded demo credentials — in production use identity/database
            var validUser = _config["Auth:Username"];
            var validPass = _config["Auth:Password"];

            if (request.Username != validUser || request.Password != validPass)
            {
                _logger.LogWarning("Failed login attempt for username: {Username}", request.Username);
                return Unauthorized(ApiResponse<object>.Fail("Invalid username or password."));
            }

            var token = _jwtService.GenerateToken(request.Username, "Admin");
            _logger.LogInformation("Token issued for user: {Username}", request.Username);

            return Ok(ApiResponse<TokenResponse>.Ok(new TokenResponse
            {
                Token = token,
                ExpiresIn = "8 hours"
            }, "Token generated successfully."));
        }
    }

    public class LoginRequest
    {
        [Required] public string Username { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
    }

    public class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public string ExpiresIn { get; set; } = string.Empty;
    }
}
