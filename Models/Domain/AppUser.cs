namespace CivicConnect.Models.Domain;

// Represents a user account in the system
public sealed class AppUser
{
    // Unique identifier for the user (GUID string)
    public string Id { get; }                 // GUID string

    // Username (must be unique)
    public string UserName { get; }           // unique

    // Hashed password (base64-encoded PBKDF2 hash)
    public string PasswordHash { get; }       // base64(pbkd2 hash)

    // Salt used for password hashing (base64-encoded)
    public string PasswordSalt { get; }       // base64(salt)

    // User role ("User" or "Admin")
    public string Role { get; }               // "User" | "Admin"

    // Creates a new AppUser, validating all required fields
    public AppUser(string id, string userName, string passwordHash, string passwordSalt, string role)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id required", nameof(id));
        if (string.IsNullOrWhiteSpace(userName)) throw new ArgumentException("UserName required", nameof(userName));
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("PasswordHash required", nameof(passwordHash));
        if (string.IsNullOrWhiteSpace(passwordSalt)) throw new ArgumentException("PasswordSalt required", nameof(passwordSalt));
        if (string.IsNullOrWhiteSpace(role)) throw new ArgumentException("Role required", nameof(role));
        Id = id; UserName = userName; PasswordHash = passwordHash; PasswordSalt = passwordSalt; Role = role;
    }
}