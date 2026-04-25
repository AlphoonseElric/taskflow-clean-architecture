using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Application.UseCases;

/// <summary>Registers a new user account and returns the new user identifier.</summary>
public sealed class RegisterUserHandler
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IDateTimeProvider _clock;

    /// <summary>Initializes the handler with its dependencies.</summary>
    public RegisterUserHandler(IUserRepository users, IPasswordHasher hasher, IDateTimeProvider clock)
    {
        _users = users;
        _hasher = hasher;
        _clock = clock;
    }

    /// <summary>Executes the registration use case.</summary>
    public async Task<Result<Guid>> HandleAsync(RegisterUserCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var existing = await _users.GetByEmailAsync(command.Email.Trim().ToLowerInvariant(), ct);
        if (existing is not null)
            return Error.EmailAlreadyExists;

        Email email;
        try
        {
            email = Email.Create(command.Email);
        }
        catch (DomainException ex) when (ex.Cause is not null)
        {
            return Error.FromDomain(ex.Cause);
        }

        var hash = _hasher.Hash(command.Password);
        var user = User.Create(Guid.NewGuid(), email, hash, _clock.UtcNow);
        await _users.CreateAsync(user, ct);
        return user.Id;
    }
}
