using System.Text;
using System.Text.Json;
using TechMove.Shared.Dtos;
using TechMove.Web.Interfaces;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Services;

public class AuthService : IAuthService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IHttpContextAccessor accessor, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _httpContextAccessor = accessor;
        _configuration = configuration;
        _logger = logger;
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.Session.GetString("IsLoggedIn") == "true";

    public async Task<UserDto?> LoginAsync(string username, string password)
    {
        var apiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7233/";
        var loginUrl = $"{apiBaseUrl}api/Auth/Login";

        _logger.LogInformation("Calling API: {LoginUrl}", loginUrl);

        using var httpClient = new HttpClient();
        var loginData = new { username, password };
        var content = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync(loginUrl, content);

        var json = await response.Content.ReadAsStringAsync();
        _logger.LogInformation("API Response: {Json}", json);

        if (response.IsSuccessStatusCode)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var success = root.GetProperty("success").GetBoolean();
            if (success)
            {
                var userElement = root.GetProperty("user");
                var token = root.GetProperty("token").GetString();

                var user = new UserDto
                {
                    UserID = userElement.GetProperty("userID").GetInt32(),
                    Username = userElement.GetProperty("username").GetString() ?? "",
                    Role = (UserRoles)userElement.GetProperty("role").GetInt32(),
                    Token = token ?? ""
                };

                // Handle nullable ClientID
                if (userElement.TryGetProperty("clientID", out var clientIdProp) && clientIdProp.ValueKind != JsonValueKind.Null)
                {
                    user.ClientID = clientIdProp.GetInt32();
                }

                // Handle nullable ClientName
                if (userElement.TryGetProperty("clientName", out var clientNameProp) && clientNameProp.ValueKind != JsonValueKind.Null)
                {
                    user.ClientName = clientNameProp.GetString();
                }

                return user;
            }
        }

        return null;
    }

    public Task LogoutAsync()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context != null)
        {
            context.Session.Clear();
        }
        return Task.CompletedTask;
    }
}