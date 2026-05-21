namespace ERP.Infrastructure.Security;
public class JwtSettings
{
public const string SectionName = "JwtSettings";

    private string _secretKey = string.Empty;
    /// Thrown when the key is set to a value shorter than 16 characters.
    /// </exception>
    public string SecretKey
    {
        get => _secretKey;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 16)
                throw new InvalidOperationException(
                    "JWT secret key must be at least 16 characters long.");
            _secretKey = value;
        }
    }
public string Issuer { get; set; } = "ERP.System";
public string Audience { get; set; } = "ERP.System.Users";
public int AccessTokenExpirationMinutes { get; set; } = 60;
public int RefreshTokenExpirationDays { get; set; } = 7;
}
