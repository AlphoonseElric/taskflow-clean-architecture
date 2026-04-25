using NSubstitute;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.UseCases;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Tests.Unit.Application;

public sealed class GetTaskByIdHandlerTests
{
    private readonly ITaskRepository _tasks = Substitute.For<ITaskRepository>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly GetTaskByIdHandler _sut;
    private readonly Guid _userId = Guid.NewGuid();

    public GetTaskByIdHandlerTests()
    {
        _sut = new GetTaskByIdHandler(_tasks, _currentUser);
        _currentUser.UserId.Returns(_userId);
    }

    [Fact]
    public async Task HandleAsync_TaskExistsAndOwned_ReturnsTaskResponse()
    {
        var task = TaskItem.Create(Guid.NewGuid(), _userId, "My Task", null, null, DateTimeOffset.UtcNow);
        _tasks.GetByIdAsync(task.Id).Returns(task);

        var result = await _sut.HandleAsync(new GetTaskByIdQuery(task.Id));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Title.Should().Be("My Task");
    }

    [Fact]
    public async Task HandleAsync_TaskNotFound_ReturnsNotFoundError()
    {
        _tasks.GetByIdAsync(Arg.Any<Guid>()).Returns((TaskItem?)null);

        var result = await _sut.HandleAsync(new GetTaskByIdQuery(Guid.NewGuid()));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.NotFound);
    }

    [Fact]
    public async Task HandleAsync_TaskBelongsToAnotherUser_ReturnsForbiddenError()
    {
        var otherUserId = Guid.NewGuid();
        var task = TaskItem.Create(Guid.NewGuid(), otherUserId, "Their Task", null, null, DateTimeOffset.UtcNow);
        _tasks.GetByIdAsync(task.Id).Returns(task);

        var result = await _sut.HandleAsync(new GetTaskByIdQuery(task.Id));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.Forbidden);
    }
}
