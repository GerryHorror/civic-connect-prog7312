using CivicConnect.Models.Domain;

namespace CivicConnect.Infrastructure.InMemory;

// In-memory implementation of IUserRepository using UserMemoryStore
public sealed class UserRepository : CivicConnect.Services.Abstractions.IUserRepository
{
    private readonly UserMemoryStore _store;

    public UserRepository(UserMemoryStore store) => _store = store;

    // Adds a new user if the username is not already taken
    public Task<bool> CreateAsync(AppUser user, CancellationToken ct) => Task.FromResult(_store.TryAdd(user));

    // Finds a user by username
    public Task<AppUser?> FindByUserNameAsync(string userName, CancellationToken ct)
    {
        _store.TryGetByName(userName, out var u); return Task.FromResult(u);
    }

    // Finds a user by ID
    public Task<AppUser?> FindByIdAsync(string id, CancellationToken ct)
    {
        _store.TryGetById(id, out var u); return Task.FromResult(u);
    }

    // Gets all users in the store
    public Task<IEnumerable<AppUser>> GetAllAsync(CancellationToken ct) => Task.FromResult(_store.EnumerateAll());
}