using TechMove.Shared.Dtos;

namespace TechMove.Web.Interfaces
{
    public interface IAuthService
    {
            Task<UserDto?> LoginAsync(string username, string password);
            Task LogoutAsync();
            bool IsAuthenticated { get; }
    }
}
