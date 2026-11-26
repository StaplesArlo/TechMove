#nullable disable
using static TechMove.Shared.EnumValues;

namespace TechMove.Shared.Dtos
{
    public class UserDto
    {
        public int UserID { get; set; }
        public string Username { get; set; } 
        public UserRoles Role { get; set; }
        public string Token { get; set; } 
        public int? ClientID { get; set; }
        public string ClientName { get; set; }
    }
}