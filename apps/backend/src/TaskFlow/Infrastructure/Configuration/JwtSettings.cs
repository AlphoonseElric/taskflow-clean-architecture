namespace TaskFlow.Infrastructure.Configuration;

/// <summary>Strongly-typed binding for the <c>Jwt</c> section in appsettings.</summary>
public sealed class JwtSettings
{
    /// <summary>Gets or sets the token issuer.</summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Gets or sets the token audience.</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>Gets or sets the HMAC-SHA256 signing secret (≥ 32 chars).</summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the token lifetime in minutes.</summary>
    public int ExpirationMinutes { get; set; } = 60;
}
