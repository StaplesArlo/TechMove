using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Interfaces
{
    public interface IUserAuthService
    {
        Task<UserDto?> AuthenticateAsync(string username, string password);
        Task<bool> ValidateTokenAsync(string token);
        string GenerateToken(string username, UserRoles role);
        Task<UserDto?> GetUserByClientIdAsync(int clientId);
    }
}