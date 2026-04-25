using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases;

namespace TaskFlow.Tests.Integration.Api;

public sealed class TasksControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TasksControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static string UniqueEmail() => $"test-{Guid.NewGuid():N}@example.com";

    private async Task<HttpClient> CreateAuthenticatedClientAsync(string? email = null, string password = "Password1!")
    {
        var client = _factory.CreateClient();
        var resolvedEmail = email ?? UniqueEmail();

        await client.PostAsJsonAsync("api/auth/register", new RegisterUserCommand(resolvedEmail, password));

        var loginResponse = await client.PostAsJsonAsync("api/auth/login", new LoginUserCommand(resolvedEmail, password));
        var auth = await loginResponse.Content.ReadFromJsonAsync<AuthTokenResponse>();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
        return client;
    }

    // ── Authorization ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetTasks_WithoutToken_Returns401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("api/tasks");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // ── GET /api/tasks ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetTasks_WithValidToken_Returns200WithPagedResult()
    {
        using var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("api/tasks");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<PagedResponse<TaskResponse>>();
        body.Should().NotBeNull();
        body!.Items.Should().NotBeNull();
    }

    [Fact]
    public async Task GetTasks_WithStatusFilter_Returns200()
    {
        using var client = await CreateAuthenticatedClientAsync();
        await client.PostAsJsonAsync("api/tasks", new CreateTaskCommand("Filtered task", null, null, "InProgress"));

        var response = await client.GetAsync("api/tasks?status=InProgress");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<PagedResponse<TaskResponse>>();
        body!.Items.Should().AllSatisfy(t => t.Status.Should().Be("InProgress"));
    }

    // ── POST /api/tasks ────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateTask_WithValidData_Returns201()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var command = new CreateTaskCommand("My new task", "A description", null);

        var response = await client.PostAsJsonAsync("api/tasks", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<OperationResponse<Guid>>();
        body!.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateTask_WithEmptyTitle_Returns400()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var command = new CreateTaskCommand("", null, null);

        var response = await client.PostAsJsonAsync("api/tasks", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateTask_WithTitleTooLong_Returns400()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var command = new CreateTaskCommand(new string('x', 201), null, null);

        var response = await client.PostAsJsonAsync("api/tasks", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateTask_WithPastDueDate_Returns400()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var command = new CreateTaskCommand("Task with past due", null, DateTimeOffset.UtcNow.AddDays(-1));

        var response = await client.PostAsJsonAsync("api/tasks", command);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateTask_WithoutToken_Returns401()
    {
        using var client = _factory.CreateClient();
        var command = new CreateTaskCommand("Unauthorized task", null, null);

        var response = await client.PostAsJsonAsync("api/tasks", command);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ── GET /api/tasks/{id} ────────────────────────────────────────────────────

    [Fact]
    public async Task GetTaskById_WithOwnTask_Returns200()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var createResponse = await client.PostAsJsonAsync("api/tasks", new CreateTaskCommand("My task", null, null));
        var created = await createResponse.Content.ReadFromJsonAsync<OperationResponse<Guid>>();

        var response = await client.GetAsync($"api/tasks/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<TaskResponse>();
        body!.Title.Should().Be("My task");
    }

    [Fact]
    public async Task GetTaskById_WithNonExistentId_Returns404()
    {
        using var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync($"api/tasks/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTaskById_WithAnotherUsersTask_Returns403()
    {
        using var ownerClient = await CreateAuthenticatedClientAsync();
        var createResponse = await ownerClient.PostAsJsonAsync("api/tasks", new CreateTaskCommand("Owner task", null, null));
        var created = await createResponse.Content.ReadFromJsonAsync<OperationResponse<Guid>>();

        using var otherClient = await CreateAuthenticatedClientAsync();
        var response = await otherClient.GetAsync($"api/tasks/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ── PUT /api/tasks/{id} ────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateTask_WithOwnTask_Returns200()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var createResponse = await client.PostAsJsonAsync("api/tasks", new CreateTaskCommand("Original title", null, null));
        var created = await createResponse.Content.ReadFromJsonAsync<OperationResponse<Guid>>();

        var updateCommand = new UpdateTaskCommand(Guid.Empty, "Updated title", "New description", null, "InProgress");
        var response = await client.PutAsJsonAsync($"api/tasks/{created!.Id}", updateCommand);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ConfirmationResponse>();
        body!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateTask_WithNonExistentId_Returns404()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var command = new UpdateTaskCommand(Guid.Empty, "Title", null, null);

        var response = await client.PutAsJsonAsync($"api/tasks/{Guid.NewGuid()}", command);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateTask_WithAnotherUsersTask_Returns403()
    {
        using var ownerClient = await CreateAuthenticatedClientAsync();
        var createResponse = await ownerClient.PostAsJsonAsync("api/tasks", new CreateTaskCommand("Owner task", null, null));
        var created = await createResponse.Content.ReadFromJsonAsync<OperationResponse<Guid>>();

        using var otherClient = await CreateAuthenticatedClientAsync();
        var command = new UpdateTaskCommand(Guid.Empty, "Hacked title", null, null);
        var response = await otherClient.PutAsJsonAsync($"api/tasks/{created!.Id}", command);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ── DELETE /api/tasks/{id} ─────────────────────────────────────────────────

    [Fact]
    public async Task DeleteTask_WithOwnTask_Returns200()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var createResponse = await client.PostAsJsonAsync("api/tasks", new CreateTaskCommand("Task to delete", null, null));
        var created = await createResponse.Content.ReadFromJsonAsync<OperationResponse<Guid>>();

        var response = await client.DeleteAsync($"api/tasks/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ConfirmationResponse>();
        body!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteTask_WithNonExistentId_Returns404()
    {
        using var client = await CreateAuthenticatedClientAsync();

        var response = await client.DeleteAsync($"api/tasks/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteTask_WithAnotherUsersTask_Returns403()
    {
        using var ownerClient = await CreateAuthenticatedClientAsync();
        var createResponse = await ownerClient.PostAsJsonAsync("api/tasks", new CreateTaskCommand("Owner task", null, null));
        var created = await createResponse.Content.ReadFromJsonAsync<OperationResponse<Guid>>();

        using var otherClient = await CreateAuthenticatedClientAsync();
        var response = await otherClient.DeleteAsync($"api/tasks/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
