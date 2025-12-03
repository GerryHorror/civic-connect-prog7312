using System.Security.Claims;
using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;
using CivicConnect.Services.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CivicConnect.Services;

// Service for user authentication and authorization. Implements IAuthService.
public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IHttpContextAccessor _http;

    public AuthService(IUserRepository users, IHttpContextAccessor http)
    {
        _users = users; _http = http;
    }

    public string? CurrentUserId => _http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    public string? CurrentUserName => _http.HttpContext?.User.Identity?.Name;
    public bool IsAdmin => _http.HttpContext?.User.IsInRole(AppRoles.Admin) ?? false;

    // Registers a new user with the given username, password, and role (admin or user).
    public async Task<(bool ok, string? error)> RegisterAsync(string userName, string password, bool admin, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            return (false, "Username and password are required.");

        var existing = await _users.FindByUserNameAsync(userName, ct);
        if (existing is not null) return (false, "Username already exists.");

        var (hash, salt) = PasswordHasher.HashNew(password);
        var user = new AppUser(Guid.NewGuid().ToString("N"), userName.Trim(), hash, salt, admin ? AppRoles.Admin : AppRoles.User);

        var added = await _users.CreateAsync(user, ct);
        if (!added) return (false, "Could not create user.");

        return (true, null);
    }

    // Logs in a user by validating credentials and setting authentication cookies.
    public async Task<(bool ok, string? error)> LoginAsync(string userName, string password, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            return (false, "Please enter your username and password.");

        var user = await _users.FindByUserNameAsync(userName, ct);
        if (user is null) return (false, "Invalid Username or Password.");

        if (!PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
            return (false, "Invalid Username or Password.");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await _http.HttpContext!.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = true });

        return (true, null);
    }

    // Logs out the current user by clearing the authentication cookies.
    public Task LogoutAsync(CancellationToken ct) =>
        _http.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}