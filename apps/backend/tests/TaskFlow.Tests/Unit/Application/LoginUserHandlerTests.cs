using NSubstitute;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.UseCases;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Tests.Unit.Application;

public sealed class LoginUserHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly IJwtTokenGenerator _tokenGen = Substitute.For<IJwtTokenGenerator>();
    private readonly LoginUserHandler _sut;

    private readonly User _user = User.Create(
        Guid.NewGuid(), Email.Create("user@example.com"), "hashed", DateTimeOffset.UtcNow);

    public LoginUserHandlerTests()
    {
        _sut = new LoginUserHandler(_users, _hasher, _tokenGen);
        _tokenGen.Generate(Arg.Any<User>()).Returns(("token_value", DateTimeOffset.UtcNow.AddHours(1)));
    }

    [Fact]
    public async Task HandleAsync_ValidCredentials_ReturnsToken()
    {
        _users.GetByEmailAsync("user@example.com").Returns(_user);
        _hasher.Verify("Password1!", "hashed").Returns(true);

        var result = await _sut.HandleAsync(new LoginUserCommand("user@example.com", "Password1!"));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Token.Should().Be("token_value");
    }

    [Fact]
    public async Task HandleAsync_UserNotFound_ReturnsInvalidCredentials()
    {
        _users.GetByEmailAsync(Arg.Any<string>()).Returns((User?)null);

        var result = await _sut.HandleAsync(new LoginUserCommand("unknown@example.com", "pass"));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.InvalidCredentials);
    }

    [Fact]
    public async Task HandleAsync_WrongPassword_ReturnsInvalidCredentials()
    {
        _users.GetByEmailAsync("user@example.com").Returns(_user);
        _hasher.Verify(Arg.Any<string>(), "hashed").Returns(false);

        var result = await _sut.HandleAsync(new LoginUserCommand("user@example.com", "WrongPass"));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.InvalidCredentials);
    }
}
