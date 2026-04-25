namespace TaskFlow.Application.UseCases;

/// <summary>Request to register a new user account.</summary>
public sealed record RegisterUserCommand(string Email, string Password);
