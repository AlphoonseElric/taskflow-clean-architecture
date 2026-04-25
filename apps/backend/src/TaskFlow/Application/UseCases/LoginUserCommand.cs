namespace TaskFlow.Application.UseCases;

/// <summary>Request to authenticate with email and password.</summary>
public sealed record LoginUserCommand(string Email, string Password);
