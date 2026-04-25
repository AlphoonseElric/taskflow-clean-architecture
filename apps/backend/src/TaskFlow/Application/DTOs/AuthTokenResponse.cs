namespace TaskFlow.Application.DTOs;

/// <summary>Returned by successful login and register operations.</summary>
public sealed record AuthTokenResponse(string Token, DateTimeOffset ExpiresAt);
