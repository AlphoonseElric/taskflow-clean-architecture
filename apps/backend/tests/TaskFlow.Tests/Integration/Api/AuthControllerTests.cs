using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases;

namespace TaskFlow.Tests.Integration.Api;

public sealed class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AuthControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static string UniqueEmail() => $"test-{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task Register_WithValidData_Returns201()
    {
        using var client = _factory.CreateClient();
        var command = new RegisterUserCommand(UniqueEmail(), "Password1!");

        var response = await client.PostAsJsonAsync("api/auth/register", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_Returns409()
    {
        using var client = _factory.CreateClient();
        var command = new RegisterUserCommand(UniqueEmail(), "Password1!");

        await client.PostAsJsonAsync("api/auth/register", command);
        var response = await client.PostAsJsonAsync("api/auth/register", command);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Login_WithValidCredentials_Returns200WithToken()
    {
        using var client = _factory.CreateClient();
        var email = UniqueEmail();
        await client.PostAsJsonAsync("api/auth/register", new RegisterUserCommand(email, "Password1!"));

        var response = await client.PostAsJsonAsync("api/auth/login", new LoginUserCommand(email, "Password1!"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("token");
        content.Should().Contain("expiresAt");
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        using var client = _factory.CreateClient();
        var email = UniqueEmail();
        await client.PostAsJsonAsync("api/auth/register", new RegisterUserCommand(email, "Password1!"));

        var response = await client.PostAsJsonAsync("api/auth/login", new LoginUserCommand(email, "WrongPassword"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_WithNonExistentEmail_Returns401()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/auth/login", new LoginUserCommand(UniqueEmail(), "Password1!"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ── Validation ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Register_WithInvalidEmailFormat_Returns400()
    {
        using var client = _factory.CreateClient();
        var command = new RegisterUserCommand("not-an-email", "Password1!");

        var response = await client.PostAsJsonAsync("api/auth/register", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_WithEmptyEmail_Returns400()
    {
        using var client = _factory.CreateClient();
        var command = new RegisterUserCommand("", "Password1!");

        var response = await client.PostAsJsonAsync("api/auth/register", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_WithPasswordTooShort_Returns400()
    {
        using var client = _factory.CreateClient();
        var command = new RegisterUserCommand(UniqueEmail(), "abc");

        var response = await client.PostAsJsonAsync("api/auth/register", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithEmptyEmail_Returns400()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("api/auth/login", new LoginUserCommand("", "Password1!"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_Returns201WithUserIdInBody()
    {
        using var client = _factory.CreateClient();
        var command = new RegisterUserCommand(UniqueEmail(), "Password1!");

        var response = await client.PostAsJsonAsync("api/auth/register", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<OperationResponse<Guid>>();
        body!.Id.Should().NotBeEmpty();
        body.Message.Should().NotBeNullOrWhiteSpace();
    }
}
