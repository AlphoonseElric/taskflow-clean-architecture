using FluentAssertions;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Tests.Unit.Domain;

public sealed class EmailTests
{
    [Theory]
    [InlineData("user@example.com", "user@example.com")]
    [InlineData("USER@EXAMPLE.COM", "user@example.com")]
    [InlineData("user+tag@sub.domain.org", "user+tag@sub.domain.org")]
    public void Create_ValidEmail_ReturnsNormalizedLowercase(string input, string expected)
    {
        var email = Email.Create(input);
        email.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("notanemail")]
    [InlineData("@nodomain")]
    [InlineData("user@nodot")]
    public void Create_InvalidEmail_ThrowsDomainExceptionWithInvalidEmailError(string input)
    {
        Action act = () => Email.Create(input);
        act.Should().Throw<DomainException>()
           .Which.Cause.Should().BeOfType<InvalidEmailError>();
    }

    [Fact]
    public void Create_EmailWithLeadingAndTrailingSpaces_TrimsBeforeNormalizing()
    {
        var email = Email.Create("  User@Example.COM  ");
        email.Value.Should().Be("user@example.com");
    }

    [Fact]
    public void Equals_SameAddressDifferentCase_AreEqual()
    {
        var a = Email.Create("user@example.com");
        var b = Email.Create("USER@EXAMPLE.COM");
        a.Should().Be(b);
    }
}
