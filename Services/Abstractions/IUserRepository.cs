using CivicConnect.Models.Domain;

namespace CivicConnect.Services.Abstractions;

// Repository interface for managing application users. Includes methods for creating users and retrieving users by username or ID.
public interface IUserRepository
{
    Task<bool> CreateAsync(AppUser user, CancellationToken ct);

    Task<AppUser?> FindByUserNameAsync(string userName, CancellationToken ct);

    Task<AppUser?> FindByIdAsync(string id, CancellationToken ct);

    Task<IEnumerable<AppUser>> GetAllAsync(CancellationToken ct);
}