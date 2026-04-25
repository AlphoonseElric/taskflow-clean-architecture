using NSubstitute;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.UseCases;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Tests.Unit.Application;

public sealed class UpdateTaskHandlerTests
{
    private readonly ITaskRepository _tasks = Substitute.For<ITaskRepository>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly IDateTimeProvider _clock = Substitute.For<IDateTimeProvider>();
    private readonly UpdateTaskHandler _sut;
    private readonly Guid _userId = Guid.NewGuid();

    public UpdateTaskHandlerTests()
    {
        _sut = new UpdateTaskHandler(_tasks, _currentUser, _clock);
        _currentUser.UserId.Returns(_userId);
        _clock.UtcNow.Returns(DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task HandleAsync_OwnedTask_UpdatesAndReturnsSuccess()
    {
        var task = TaskItem.Create(Guid.NewGuid(), _userId, "Old Title", null, null, DateTimeOffset.UtcNow);
        _tasks.GetByIdAsync(task.Id).Returns(task);

        var result = await _sut.HandleAsync(new UpdateTaskCommand(task.Id, "New Title", null, null));

        result.IsSuccess.Should().BeTrue();
        await _tasks.Received(1).UpdateAsync(Arg.Is<TaskItem>(t => t.Title == "New Title"));
    }

    [Fact]
    public async Task HandleAsync_TaskNotFound_ReturnsNotFoundError()
    {
        _tasks.GetByIdAsync(Arg.Any<Guid>()).Returns((TaskItem?)null);

        var result = await _sut.HandleAsync(new UpdateTaskCommand(Guid.NewGuid(), "Title", null, null));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.NotFound);
    }

    [Fact]
    public async Task HandleAsync_TaskBelongsToAnotherUser_ReturnsForbiddenError()
    {
        var task = TaskItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Task", null, null, DateTimeOffset.UtcNow);
        _tasks.GetByIdAsync(task.Id).Returns(task);

        var result = await _sut.HandleAsync(new UpdateTaskCommand(task.Id, "New Title", null, null));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.Forbidden);
    }
}
