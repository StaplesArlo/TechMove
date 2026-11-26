using Microsoft.AspNetCore.Mvc;
using TechMove.Web.Interfaces;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (_authService.IsAuthenticated)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        _logger.LogInformation("Login attempt for user: {Username}", username);

        var user = await _authService.LoginAsync(username, password);

        if (user != null)
        {
            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());

            if (user.ClientID.HasValue)
            {
                HttpContext.Session.SetInt32("ClientID", user.ClientID.Value);
            }

            TempData["Success"] = $"Welcome {user.Username}! ({user.Role})";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        _logger.LogWarning("Failed login attempt for user: {Username}", username);
        ModelState.AddModelError("", "Invalid username or password");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        TempData["Success"] = "You have been logged out successfully.";
        return RedirectToAction("Login", "Auth");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}