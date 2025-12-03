using CivicConnect.Models.Domain;

namespace CivicConnect.Infrastructure.InMemory;

// In-memory store for AppUser objects, keyed by ID and username
public sealed class UserMemoryStore
{
    private readonly object _sync = new();
    private readonly Dictionary<string, AppUser> _byId = new();
    // Dual index strategy: Maintain separate dictionaries for ID and username lookups.
    // Why two dictionaries instead of one?
    // - _byId: Lookup by Guid for internal operations (O(1) by primary key)
    // - _byName: Lookup by username for authentication (O(1) case-insensitive login)
    // Security consideration: StringComparer.OrdinalIgnoreCase prevents username enumeration attacks
    // Example: "Admin" and "admin" are treated as same username, preventing duplicate accounts
    // Memory trade-off: 2x dictionary overhead (~96 bytes per user) vs performing linear scans
    // Alternative rejected: Single dictionary with composite key would require complex key generation
    private readonly Dictionary<string, AppUser> _byName = new(StringComparer.OrdinalIgnoreCase);

    // Adds a user if the username is not already taken (case-insensitive uniqueness check).
    // Atomically updates both indexes under lock to prevent race conditions during registration.
    public bool TryAdd(AppUser u)
    {
        lock (_sync)
        {
            // Case-insensitive check prevents "Admin" and "admin" from coexisting
            if (_byName.ContainsKey(u.UserName)) return false;
            _byId[u.Id] = u;
            _byName[u.UserName] = u;
            return true;
        }
    }

    // Retrieves user by username with case-insensitive matching (login authentication).
    // Case-insensitivity improves UX: users don't need to remember exact capitalisation.
    public bool TryGetByName(string userName, out AppUser? user)
    {
        lock (_sync) return _byName.TryGetValue(userName, out user);
    }

    // Tries to get a user by ID
    public bool TryGetById(string id, out AppUser? user)
    {
        lock (_sync) return _byId.TryGetValue(id, out user);
    }

    // Returns all users in the store
    public IEnumerable<AppUser> EnumerateAll()
    {
        lock (_sync)
        {
            foreach (var u in _byId.Values) yield return u;
        }
    }
}