using FluentAssertions;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Tests.Unit.Domain;

public sealed class TaskItemTests
{
    private static readonly Guid TaskId = Guid.NewGuid();
    private static readonly Guid UserId = Guid.NewGuid();
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void Create_ValidTitle_ReturnsTaskWithPendingStatus()
    {
        var task = TaskItem.Create(TaskId, UserId, "My Task", null, null, Now);

        task.Id.Should().Be(TaskId);
        task.UserId.Should().Be(UserId);
        task.Title.Should().Be("My Task");
        task.Status.Should().Be(TaskItemStatus.Pending);
        task.CreatedAt.Should().Be(Now);
    }

    [Fact]
    public void Create_EmptyTitle_ThrowsDomainExceptionWithInvalidTitleError()
    {
        Action act = () => TaskItem.Create(TaskId, UserId, "", null, null, Now);
        act.Should().Throw<DomainException>()
           .Which.Cause.Should().BeOfType<InvalidTitleError>();
    }

    [Fact]
    public void Create_WhitespaceTitle_ThrowsDomainExceptionWithInvalidTitleError()
    {
        Action act = () => TaskItem.Create(TaskId, UserId, "   ", null, null, Now);
        act.Should().Throw<DomainException>()
           .Which.Cause.Should().BeOfType<InvalidTitleError>();
    }

    [Fact]
    public void Create_TitleOf201Chars_ThrowsDomainExceptionWithInvalidTitleError()
    {
        var longTitle = new string('x', 201);
        Action act = () => TaskItem.Create(TaskId, UserId, longTitle, null, null, Now);
        act.Should().Throw<DomainException>()
           .Which.Cause.Should().BeOfType<InvalidTitleError>();
    }

    [Fact]
    public void Create_TitleOf200Chars_Succeeds()
    {
        var title = new string('x', 200);
        var task = TaskItem.Create(TaskId, UserId, title, null, null, Now);
        task.Title.Should().HaveLength(200);
    }

    [Fact]
    public void Transition_PendingToInProgress_UpdatesStatus()
    {
        var task = TaskItem.Create(TaskId, UserId, "Task", null, null, Now);
        task.Transition(TaskItemStatus.InProgress, Now);
        task.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public void Transition_InProgressToDone_UpdatesStatus()
    {
        var task = TaskItem.Create(TaskId, UserId, "Task", null, null, Now);
        task.Transition(TaskItemStatus.InProgress, Now);
        task.Transition(TaskItemStatus.Done, Now);
        task.Status.Should().Be(TaskItemStatus.Done);
    }

    [Fact]
    public void Transition_DoneToInProgress_UpdatesStatus()
    {
        var task = TaskItem.Create(TaskId, UserId, "Task", null, null, Now);
        task.Transition(TaskItemStatus.InProgress, Now);
        task.Transition(TaskItemStatus.Done, Now);
        task.Transition(TaskItemStatus.InProgress, Now);
        task.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public void Transition_DoneToPending_ThrowsDomainExceptionWithInvalidStatusTransitionError()
    {
        var task = TaskItem.Create(TaskId, UserId, "Task", null, null, Now);
        task.Transition(TaskItemStatus.InProgress, Now);
        task.Transition(TaskItemStatus.Done, Now);

        Action act = () => task.Transition(TaskItemStatus.Pending, Now);

        act.Should().Throw<DomainException>()
           .Which.Cause.Should().BeOfType<InvalidStatusTransitionError>();
    }

    [Fact]
    public void Update_ValidTitle_UpdatesTitleDescriptionAndTimestamp()
    {
        var task = TaskItem.Create(TaskId, UserId, "Old Title", null, null, Now);
        var later = Now.AddHours(1);

        task.Update("New Title", "A description", null, later);

        task.Title.Should().Be("New Title");
        task.Description.Should().Be("A description");
        task.UpdatedAt.Should().Be(later);
    }

    [Fact]
    public void Update_EmptyTitle_ThrowsDomainExceptionWithInvalidTitleError()
    {
        var task = TaskItem.Create(TaskId, UserId, "Task", null, null, Now);

        Action act = () => task.Update("", null, null, Now);

        act.Should().Throw<DomainException>()
           .Which.Cause.Should().BeOfType<InvalidTitleError>();
    }
}
