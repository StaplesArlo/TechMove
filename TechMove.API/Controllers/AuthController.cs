using Microsoft.AspNetCore.Mvc;
using TechMove.API.Interfaces;

namespace TechMove.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IUserAuthService authService, ILogger<AuthController> logger) : ControllerBase
    {
        private readonly IUserAuthService _authService = authService;
        private readonly ILogger<AuthController> _logger = logger;

        [HttpPost("Login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Username and password are required" });
            }

            var user = await _authService.AuthenticateAsync(request.Username, request.Password);

            if (user != null)
            {
                return Ok(new
                {
                    success = true,
                    user = new { user.UserID, user.Username, user.Role, user.ClientID, user.ClientName },
                    token = user.Token
                });
            }

            return Unauthorized(new { message = "Invalid username or password" });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}