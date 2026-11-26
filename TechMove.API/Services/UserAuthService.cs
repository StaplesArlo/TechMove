using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TechMove.API.Data;
using TechMove.API.Interfaces;
using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Services
{
    public class UserAuthService : IUserAuthService
    {
        private readonly DBContext _context;
        private readonly ILogger<UserAuthService> _logger;
        private readonly string _secretKey = "TechMoveSecretKey2026ForJWTTokenGeneration!";

        public UserAuthService(DBContext context, ILogger<UserAuthService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<UserDto?> AuthenticateAsync(string username, string password)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Client)
                    .FirstOrDefaultAsync(u => u.Username == username);

                if (user != null && user.Password == password)
                {
                    var token = GenerateToken(user.Username, user.Role);

                    _logger.LogInformation("User {Username} authenticated successfully", username);

                    return new UserDto
                    {
                        UserID = user.UserID,
                        Username = user.Username,
                        Role = user.Role,
                        Token = token,
                        ClientID = user.ClientID,
                        ClientName = user.Client?.Name
                    };
                }

                _logger.LogWarning("Failed authentication for user {Username}", username);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during authentication for user {Username}", username);
                return null;
            }
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_secretKey);

                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out _);

                return await Task.FromResult(true);
            }
            catch
            {
                return false;
            }
        }

        public string GenerateToken(string username, UserRoles role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<UserDto?> GetUserByClientIdAsync(int clientId)
        {
            var user = await _context.Users
                .Include(u => u.Client)
                .FirstOrDefaultAsync(u => u.ClientID == clientId);

            if (user == null) return null;

            return new UserDto
            {
                UserID = user.UserID,
                Username = user.Username,
                Role = user.Role,
                ClientID = user.ClientID,
                ClientName = user.Client?.Name
            };
        }
    }
}