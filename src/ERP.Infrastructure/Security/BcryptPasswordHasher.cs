using ERP.Domain.Services;

namespace ERP.Infrastructure.Security;
public class BcryptPasswordHasher : IPasswordHasher
{
    // BCrypt work factor (cost). Higher = more secure but slower.
    // 12 is a good default for most applications (adjust based on performance needs)
    // Production recommendation: 10-12
    private const int DefaultWorkFactor = 12;

    // The prefix used to identify BCrypt hashes
    private const string BcryptPrefix = "$2";
public string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password must not be null or empty.", nameof(password));

        return BCrypt.Net.BCrypt.HashPassword(password, DefaultWorkFactor);
    }
public bool VerifyPassword(string password, string hash)
    {
        if (string.IsNullOrEmpty(password))
            return false;

        if (string.IsNullOrEmpty(hash))
            return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Hash format is invalid or corrupted
            return false;
        }
    }
public bool NeedsRehash(string hash)
    {
        if (string.IsNullOrEmpty(hash))
            return true;

        try
        {
            // BCrypt hashes start with $2a$, $2b$, or $2y$ followed by cost factor
            // Format: $2a$12$... where 12 is the cost factor
            if (hash.Length >= 7 && hash[0] == '$')
            {
                // Extract cost factor from hash (characters 4-6)
                var costPart = hash.Substring(4, 2);
                if (int.TryParse(costPart, out int cost))
                {
                    // Rehash if the cost is lower than current default
                    return cost < DefaultWorkFactor;
                }
            }

            return false;
        }
        catch
        {
            // If we can't parse the hash, assume it needs rehash
            return true;
        }
    }
}