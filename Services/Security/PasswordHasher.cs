using System.Security.Cryptography;

namespace CivicConnect.Services.Security;

// Utility class for hashing and verifying passwords using PBKDF2 with SHA-256.
public static class PasswordHasher
{
    // Generates a new salt and hashes the given password. Returns the hash and salt as base64 strings.
    public static (string hash, string salt) HashNew(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        var saltBytes = new byte[16];
        rng.GetBytes(saltBytes);

        var hashBytes = PBKDF2(password, saltBytes);
        return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
    }

    // Verifies the given password against the provided base64-encoded hash and salt.
    // Security: Uses constant-time comparison to prevent timing attacks.
    // Timing attack vulnerability: A naive byte-by-byte comparison that exits early on the first
    // mismatch would leak information about which bytes matched, allowing attackers to gradually
    // reconstruct the hash through repeated timing measurements.
    // Mitigation: Always compares all bytes using bitwise OR accumulation (diff |= actual[i] ^ expected[i]).
    // The XOR operation returns 0 only if bytes match; any mismatch sets bits in diff.
    // By checking if diff == 0 at the end, we ensure comparison time is independent of where mismatches occur.
    public static bool Verify(string password, string base64Hash, string base64Salt)
    {
        var saltBytes = Convert.FromBase64String(base64Salt);
        var expected = Convert.FromBase64String(base64Hash);
        var actual = PBKDF2(password, saltBytes);
        // Constant-time comparison to prevent timing attacks
        if (actual.Length != expected.Length) return false;
        var diff = 0;
        for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
        return diff == 0;
    }

    // Computes the PBKDF2 hash of the password using the given salt.
    private static byte[] PBKDF2(string password, byte[] salt)
    {
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        return pbkdf2.GetBytes(32);
    }
}