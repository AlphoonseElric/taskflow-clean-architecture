using NSubstitute;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.UseCases;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Tests.Unit.Application;

public sealed class DeleteTaskHandlerTests
{
    private readonly ITaskRepository _tasks = Substitute.For<ITaskRepository>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly DeleteTaskHandler _sut;
    private readonly Guid _userId = Guid.NewGuid();

    public DeleteTaskHandlerTests()
    {
        _sut = new DeleteTaskHandler(_tasks, _currentUser);
        _currentUser.UserId.Returns(_userId);
    }

    [Fact]
    public async Task HandleAsync_OwnedTask_DeletesAndReturnsSuccess()
    {
        var task = TaskItem.Create(Guid.NewGuid(), _userId, "Task", null, null, DateTimeOffset.UtcNow);
        _tasks.GetByIdAsync(task.Id).Returns(task);

        var result = await _sut.HandleAsync(new DeleteTaskCommand(task.Id));

        result.IsSuccess.Should().BeTrue();
        await _tasks.Received(1).DeleteAsync(task.Id);
    }

    [Fact]
    public async Task HandleAsync_TaskNotFound_ReturnsNotFoundError()
    {
        _tasks.GetByIdAsync(Arg.Any<Guid>()).Returns((TaskItem?)null);

        var result = await _sut.HandleAsync(new DeleteTaskCommand(Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.NotFound);
    }

    [Fact]
    public async Task HandleAsync_TaskBelongsToAnotherUser_ReturnsForbiddenError()
    {
        var task = TaskItem.Create(Guid.NewGuid(), Guid.NewGuid(), "Task", null, null, DateTimeOffset.UtcNow);
        _tasks.GetByIdAsync(task.Id).Returns(task);

        var result = await _sut.HandleAsync(new DeleteTaskCommand(task.Id));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.Forbidden);
    }
}
