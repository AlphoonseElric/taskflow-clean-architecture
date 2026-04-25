using Npgsql;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;
using TaskFlow.Infrastructure.Persistence.Repositories;

namespace TaskFlow.Tests.Integration.Persistence;

[Collection("Database")]
public sealed class UserRepositoryTests
{
    private readonly UserRepository _repo;

    public UserRepositoryTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _repo = new UserRepository(db.ConnectionFactory);
    }

    private static User MakeUser(string? email = null) =>
        User.Create(
            Guid.NewGuid(),
            Email.Create(email ?? $"user-{Guid.NewGuid():N}@example.com"),
            "$2a$11$fakehashfortesting..............................",
            DateTimeOffset.UtcNow);

    [Fact]
    public async Task CreateAsync_Then_GetByEmailAsync_ReturnsPersistedUser()
    {
        var user = MakeUser();

        await _repo.CreateAsync(user);
        var found = await _repo.GetByEmailAsync(user.Email.Value);

        found.Should().NotBeNull();
        found!.Id.Should().Be(user.Id);
        found.Email.Value.Should().Be(user.Email.Value);
        found.PasswordHash.Should().Be(user.PasswordHash);
    }

    [Fact]
    public async Task GetByEmailAsync_WithUnknownEmail_ReturnsNull()
    {
        var result = await _repo.GetByEmailAsync("nobody@nowhere.dev");

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateEmail_ThrowsPostgresException()
    {
        var user = MakeUser();
        await _repo.CreateAsync(user);

        var act = async () => await _repo.CreateAsync(
            User.Create(Guid.NewGuid(), user.Email, user.PasswordHash, DateTimeOffset.UtcNow));

        await act.Should().ThrowAsync<PostgresException>();
    }
}
