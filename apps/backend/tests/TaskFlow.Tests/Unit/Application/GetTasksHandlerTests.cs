using NSubstitute;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.UseCases;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Tests.Unit.Application;

public sealed class GetTasksHandlerTests
{
    private readonly ITaskRepository _tasks = Substitute.For<ITaskRepository>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly GetTasksHandler _sut;
    private readonly Guid _userId = Guid.NewGuid();

    public GetTasksHandlerTests()
    {
        _sut = new GetTasksHandler(_tasks, _currentUser);
        _currentUser.UserId.Returns(_userId);
    }

    [Fact]
    public async Task HandleAsync_ReturnsPagedTasksForCurrentUser()
    {
        var now = DateTimeOffset.UtcNow;
        var task = TaskItem.Create(Guid.NewGuid(), _userId, "Task A", null, null, now);
        _tasks.GetByUserIdAsync(_userId, null, 1, 10).Returns(new List<TaskItem> { task });
        _tasks.CountByUserIdAsync(_userId, null).Returns(1);

        var result = await _sut.HandleAsync(new GetTasksQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().HaveCount(1);
        result.Value.TotalCount.Should().Be(1);
    }
}
