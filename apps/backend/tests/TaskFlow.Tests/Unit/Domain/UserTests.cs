using FluentAssertions;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Tests.Unit.Domain;

public sealed class UserTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void Create_WithValidData_SetsAllProperties()
    {
        var id = Guid.NewGuid();
        var email = Email.Create("user@example.com");
        const string hash = "bcrypt_hash_value";

        var user = User.Create(id, email, hash, Now);

        user.Id.Should().Be(id);
        user.Email.Should().Be(email);
        user.PasswordHash.Should().Be(hash);
        user.CreatedAt.Should().Be(Now);
    }
}
