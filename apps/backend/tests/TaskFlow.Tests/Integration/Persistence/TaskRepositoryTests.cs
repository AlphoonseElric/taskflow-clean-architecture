using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;
using TaskFlow.Infrastructure.Persistence.Repositories;

namespace TaskFlow.Tests.Integration.Persistence;

[Collection("Database")]
public sealed class TaskRepositoryTests
{
    private readonly TaskRepository _tasks;
    private readonly UserRepository _users;

    public TaskRepositoryTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _tasks = new TaskRepository(db.ConnectionFactory);
        _users = new UserRepository(db.ConnectionFactory);
    }

    private static DateTimeOffset Now => DateTimeOffset.UtcNow;

    private async Task<Guid> SeedUserAsync()
    {
        var user = User.Create(
            Guid.NewGuid(),
            Email.Create($"task-user-{Guid.NewGuid():N}@example.com"),
            "$2a$11$fakehashfortesting..............................",
            Now);
        await _users.CreateAsync(user);
        return user.Id;
    }

    private static TaskItem MakeTask(Guid userId, string title = "Sample task",
        TaskItemStatus status = TaskItemStatus.Pending) =>
        TaskItem.Create(Guid.NewGuid(), userId, title, "A description", null, Now, status);

    [Fact]
    public async Task CreateAsync_Then_GetByIdAsync_ReturnsSameTask()
    {
        var userId = await SeedUserAsync();
        var task = MakeTask(userId, "Buy groceries");

        await _tasks.CreateAsync(task);
        var found = await _tasks.GetByIdAsync(task.Id);

        found.Should().NotBeNull();
        found!.Id.Should().Be(task.Id);
        found.UserId.Should().Be(userId);
        found.Title.Should().Be("Buy groceries");
        found.Status.Should().Be(TaskItemStatus.Pending);
    }

    [Fact]
    public async Task GetByIdAsync_WithUnknownId_ReturnsNull()
    {
        var result = await _tasks.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsOnlyTasksForThatUser()
    {
        var ownerA = await SeedUserAsync();
        var ownerB = await SeedUserAsync();

        await _tasks.CreateAsync(MakeTask(ownerA, "Task A1"));
        await _tasks.CreateAsync(MakeTask(ownerA, "Task A2"));
        await _tasks.CreateAsync(MakeTask(ownerB, "Task B1"));

        var results = await _tasks.GetByUserIdAsync(ownerA, null, 1, 50);

        results.Should().HaveCount(c => c >= 2);
        results.Should().AllSatisfy(t => t.UserId.Should().Be(ownerA));
    }

    [Fact]
    public async Task GetByUserIdAsync_WithStatusFilter_ReturnsOnlyMatchingStatus()
    {
        var userId = await SeedUserAsync();
        await _tasks.CreateAsync(MakeTask(userId, "Pending task",    TaskItemStatus.Pending));
        await _tasks.CreateAsync(MakeTask(userId, "InProgress task", TaskItemStatus.InProgress));
        await _tasks.CreateAsync(MakeTask(userId, "Done task",       TaskItemStatus.Done));

        var results = await _tasks.GetByUserIdAsync(userId, TaskItemStatus.InProgress, 1, 50);

        results.Should().NotBeEmpty();
        results.Should().AllSatisfy(t => t.Status.Should().Be(TaskItemStatus.InProgress));
    }

    [Fact]
    public async Task CountByUserIdAsync_ReturnsCorrectTotalCount()
    {
        var userId = await SeedUserAsync();
        await _tasks.CreateAsync(MakeTask(userId));
        await _tasks.CreateAsync(MakeTask(userId));
        await _tasks.CreateAsync(MakeTask(userId));

        var total = await _tasks.CountByUserIdAsync(userId, null);

        total.Should().BeGreaterThanOrEqualTo(3);
    }

    [Fact]
    public async Task UpdateAsync_PersistsNewTitle_AndStatus()
    {
        var userId = await SeedUserAsync();
        var task = MakeTask(userId, "Original title");
        await _tasks.CreateAsync(task);

        task.Update("Updated title", "New desc", null, Now);
        task.Transition(TaskItemStatus.InProgress, Now);
        await _tasks.UpdateAsync(task);

        var found = await _tasks.GetByIdAsync(task.Id);
        found!.Title.Should().Be("Updated title");
        found.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTaskFromDatabase()
    {
        var userId = await SeedUserAsync();
        var task = MakeTask(userId, "Task to delete");
        await _tasks.CreateAsync(task);

        await _tasks.DeleteAsync(task.Id);

        var found = await _tasks.GetByIdAsync(task.Id);
        found.Should().BeNull();
    }
}
