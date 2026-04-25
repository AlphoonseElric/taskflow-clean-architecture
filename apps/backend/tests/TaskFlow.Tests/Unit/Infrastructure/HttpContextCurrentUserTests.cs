using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using TaskFlow.Infrastructure.Services;

namespace TaskFlow.Tests.Unit.Infrastructure;

public sealed class HttpContextCurrentUserTests
{
    private readonly IHttpContextAccessor _accessor = Substitute.For<IHttpContextAccessor>();
    private readonly HttpContextCurrentUser _sut;

    public HttpContextCurrentUserTests()
    {
        _sut = new HttpContextCurrentUser(_accessor);
    }

    [Fact]
    public void UserId_WhenHttpContextIsNull_ReturnsEmptyGuid()
    {
        _accessor.HttpContext.Returns((HttpContext?)null);

        _sut.UserId.Should().Be(Guid.Empty);
    }

    [Fact]
    public void UserId_WhenNameIdentifierClaimPresent_ReturnsParsedGuid()
    {
        var userId = Guid.NewGuid();
        var ctx = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.ToString())], "Bearer"))
        };
        _accessor.HttpContext.Returns(ctx);

        _sut.UserId.Should().Be(userId);
    }

    [Fact]
    public void UserId_WhenOnlySubClaimPresent_ReturnsParsedGuid()
    {
        var userId = Guid.NewGuid();
        var ctx = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(JwtRegisteredClaimNames.Sub, userId.ToString())], "Bearer"))
        };
        _accessor.HttpContext.Returns(ctx);

        _sut.UserId.Should().Be(userId);
    }

    [Fact]
    public void UserId_WhenNameIdentifierIsNotValidGuid_FallsBackToSub_ReturnsEmptyGuid()
    {
        var ctx = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, "not-a-guid")], "Bearer"))
        };
        _accessor.HttpContext.Returns(ctx);

        _sut.UserId.Should().Be(Guid.Empty);
    }

    [Fact]
    public void UserId_WhenNoIdentityClaims_ReturnsEmptyGuid()
    {
        var ctx = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity())
        };
        _accessor.HttpContext.Returns(ctx);

        _sut.UserId.Should().Be(Guid.Empty);
    }

    [Fact]
    public void IsAuthenticated_WhenHttpContextIsNull_ReturnsFalse()
    {
        _accessor.HttpContext.Returns((HttpContext?)null);

        _sut.IsAuthenticated.Should().BeFalse();
    }

    [Fact]
    public void IsAuthenticated_WhenUserIsAuthenticated_ReturnsTrue()
    {
        var ctx = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())], "Bearer"))
        };
        _accessor.HttpContext.Returns(ctx);

        _sut.IsAuthenticated.Should().BeTrue();
    }

    [Fact]
    public void IsAuthenticated_WhenIdentityIsNotAuthenticated_ReturnsFalse()
    {
        var ctx = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity())
        };
        _accessor.HttpContext.Returns(ctx);

        _sut.IsAuthenticated.Should().BeFalse();
    }
}
