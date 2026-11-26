#nullable disable
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Models;

public partial class User
{
    public int UserID { get; set; }

    public int? ClientID { get; set; }

    public string Username { get; set; }

    public string Password { get; set; }

    public UserRoles Role { get; set; }

    public virtual Client Client { get; set; }
}