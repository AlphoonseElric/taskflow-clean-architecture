using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.UseCases;

/// <summary>Authenticates a user and returns a JWT token.</summary>
public sealed class LoginUserHandler
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _tokenGen;

    /// <summary>Initializes the handler with its dependencies.</summary>
    public LoginUserHandler(IUserRepository users, IPasswordHasher hasher, IJwtTokenGenerator tokenGen)
    {
        _users = users;
        _hasher = hasher;
        _tokenGen = tokenGen;
    }

    /// <summary>Executes the login use case.</summary>
    public async Task<Result<AuthTokenResponse>> HandleAsync(LoginUserCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var user = await _users.GetByEmailAsync(command.Email.Trim().ToLowerInvariant(), ct);
        if (user is null)
            return Error.InvalidCredentials;

        if (!_hasher.Verify(command.Password, user.PasswordHash))
            return Error.InvalidCredentials;

        var (token, expiresAt) = _tokenGen.Generate(user);
        return new AuthTokenResponse(token, expiresAt);
    }
}
