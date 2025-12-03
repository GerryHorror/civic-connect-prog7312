namespace CivicConnect.Services.Abstractions;

// Service interface for authentication and user management. Includes methods for registering, logging in, and logging out users, as well as properties for accessing the current user's information.
public interface IAuthService
{
    Task<(bool ok, string? error)> RegisterAsync(string userName, string password, bool admin, CancellationToken ct);

    Task<(bool ok, string? error)> LoginAsync(string userName, string password, CancellationToken ct);

    Task LogoutAsync(CancellationToken ct);

    string? CurrentUserId { get; }    // via IHttpContextAccessor
    string? CurrentUserName { get; }
    bool IsAdmin { get; }
}