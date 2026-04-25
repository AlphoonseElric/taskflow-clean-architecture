using TaskFlow.Infrastructure.Security;

namespace TaskFlow.Tests.Unit.Infrastructure;

public sealed class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher _sut = new();

    [Fact]
    public void Hash_ReturnsNonEmptyBcryptString()
    {
        var hash = _sut.Hash("Password1!");
        hash.Should().StartWith("$2");
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        var hash = _sut.Hash("Password1!");
        _sut.Verify("Password1!", hash).Should().BeTrue();
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hash = _sut.Hash("Password1!");
        _sut.Verify("WrongPassword", hash).Should().BeFalse();
    }

    [Fact]
    public void Hash_SamePassword_ProducesDifferentHashes()
    {
        var hash1 = _sut.Hash("Password1!");
        var hash2 = _sut.Hash("Password1!");
        hash1.Should().NotBe(hash2);
    }
}
