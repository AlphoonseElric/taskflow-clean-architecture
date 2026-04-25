using NSubstitute;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.UseCases;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Tests.Unit.Application;

public sealed class RegisterUserHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly IDateTimeProvider _clock = Substitute.For<IDateTimeProvider>();
    private readonly RegisterUserHandler _sut;

    public RegisterUserHandlerTests()
    {
        _sut = new RegisterUserHandler(_users, _hasher, _clock);
        _clock.UtcNow.Returns(DateTimeOffset.UtcNow);
        _hasher.Hash(Arg.Any<string>()).Returns("hashed");
    }

    [Fact]
    public async Task HandleAsync_NewEmail_CreatesUserAndReturnsId()
    {
        _users.GetByEmailAsync(Arg.Any<string>()).Returns((User?)null);

        var result = await _sut.HandleAsync(new RegisterUserCommand("user@example.com", "Password1!"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        await _users.Received(1).CreateAsync(Arg.Any<User>());
    }

    [Fact]
    public async Task HandleAsync_DuplicateEmail_ReturnsEmailAlreadyExistsError()
    {
        var existingUser = User.Create(Guid.NewGuid(), Email.Create("user@example.com"), "hash", DateTimeOffset.UtcNow);
        _users.GetByEmailAsync(Arg.Any<string>()).Returns(existingUser);

        var result = await _sut.HandleAsync(new RegisterUserCommand("user@example.com", "Password1!"));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.EmailAlreadyExists);
        await _users.DidNotReceive().CreateAsync(Arg.Any<User>());
    }
}
