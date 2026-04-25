using NSubstitute;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.UseCases;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Tests.Unit.Application;

public sealed class CreateTaskHandlerTests
{
    private readonly ITaskRepository _tasks = Substitute.For<ITaskRepository>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly IDateTimeProvider _clock = Substitute.For<IDateTimeProvider>();
    private readonly CreateTaskHandler _sut;
    private readonly Guid _userId = Guid.NewGuid();

    public CreateTaskHandlerTests()
    {
        _sut = new CreateTaskHandler(_tasks, _currentUser, _clock);
        _currentUser.UserId.Returns(_userId);
        _clock.UtcNow.Returns(DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_CreatesTaskAndReturnsId()
    {
        var result = await _sut.HandleAsync(new CreateTaskCommand("Build API", null, null));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        await _tasks.Received(1).CreateAsync(Arg.Is<TaskItem>(t => t.UserId == _userId && t.Title == "Build API"));
    }

    [Theory]
    [InlineData("Pending", TaskItemStatus.Pending)]
    [InlineData("InProgress", TaskItemStatus.InProgress)]
    [InlineData("Done", TaskItemStatus.Done)]
    [InlineData("inprogress", TaskItemStatus.InProgress)]
    public async Task HandleAsync_WithStatus_CreatesTaskWithSpecifiedStatus(string statusInput, TaskItemStatus expected)
    {
        var result = await _sut.HandleAsync(new CreateTaskCommand("Build API", null, null, statusInput));

        result.IsSuccess.Should().BeTrue();
        await _tasks.Received(1).CreateAsync(Arg.Is<TaskItem>(t => t.Status == expected));
    }

    [Fact]
    public async Task HandleAsync_WithoutStatus_DefaultsToPending()
    {
        var result = await _sut.HandleAsync(new CreateTaskCommand("Build API", null, null));

        result.IsSuccess.Should().BeTrue();
        await _tasks.Received(1).CreateAsync(Arg.Is<TaskItem>(t => t.Status == TaskItemStatus.Pending));
    }

    [Fact]
    public async Task HandleAsync_WithInvalidStatus_ReturnsError()
    {
        var result = await _sut.HandleAsync(new CreateTaskCommand("Build API", null, null, "BogusValue"));

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("INVALID_STATUS");
        await _tasks.DidNotReceive().CreateAsync(Arg.Any<TaskItem>());
    }
}
