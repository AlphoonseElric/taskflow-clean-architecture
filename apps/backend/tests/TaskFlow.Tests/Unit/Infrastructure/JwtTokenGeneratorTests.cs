using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;
using TaskFlow.Infrastructure.Configuration;
using TaskFlow.Infrastructure.Security;

namespace TaskFlow.Tests.Unit.Infrastructure;

public sealed class JwtTokenGeneratorTests
{
    private static readonly JwtSettings Settings = new()
    {
        Issuer = "TestIssuer",
        Audience = "TestAudience",
        SecretKey = "super-secret-key-for-testing-at-least-32-chars!!",
        ExpirationMinutes = 60,
    };

    private readonly JwtTokenGenerator _sut = new(Options.Create(Settings));

    private static User MakeUser() =>
        User.Create(Guid.NewGuid(), Email.Create("user@test.com"), "hash", DateTimeOffset.UtcNow);

    [Fact]
    public void Generate_ValidUser_ReturnsNonEmptyToken()
    {
        var (token, _) = _sut.Generate(MakeUser());
        token.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Generate_ValidUser_ExpiresInTheFuture()
    {
        var (_, expiresAt) = _sut.Generate(MakeUser());
        expiresAt.Should().BeAfter(DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Generate_ValidUser_TokenContainsCorrectIssuerAndSubject()
    {
        var user = MakeUser();
        var (token, _) = _sut.Generate(user);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.Issuer.Should().Be(Settings.Issuer);
        jwt.Subject.Should().Be(user.Id.ToString());
    }

    [Fact]
    public void Generate_ValidUser_TokenContainsEmailClaim()
    {
        var user = MakeUser();
        var (token, _) = _sut.Generate(user);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var emailClaim = jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email);

        emailClaim.Should().NotBeNull();
        emailClaim!.Value.Should().Be(user.Email.Value);
    }
}
