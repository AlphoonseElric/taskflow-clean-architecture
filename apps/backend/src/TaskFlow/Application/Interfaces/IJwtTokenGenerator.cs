using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

/// <summary>JWT token generation contract.</summary>
public interface IJwtTokenGenerator
{
    /// <summary>Generates a signed JWT for <paramref name="user"/> and returns the token string with its expiry.</summary>
    (string Token, DateTimeOffset ExpiresAt) Generate(User user);
}
