using FluentAssertions;
using WorkspaceHub.Domain.Entities;

namespace WorkspaceHub.Domain.Tests.Entities;

public class WorkspaceTaskTests
{
    private readonly Guid _tenantId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidTitle_ShouldCreateTaskWithDefaultStatus()
    {
        // Act
        var task = WorkspaceTask.Create(_tenantId, "Implement feature X");

        // Assert
        task.Title.Should().Be("Implement feature X");
        task.Status.Should().Be(WorkspaceTaskStatus.Todo);
        task.Priority.Should().Be(TaskPriority.Medium);
        task.TenantId.Should().Be(_tenantId);
    }

    [Fact]
    public void Create_WithPastDueDate_ShouldThrowArgumentException()
    {
        // Act
        var act = () => WorkspaceTask.Create(
            _tenantId, "Task", dueDate: DateTime.UtcNow.AddDays(-1));

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("dueDate");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithEmptyTitle_ShouldThrowArgumentException(string? title)
    {
        // Act
        var act = () => WorkspaceTask.Create(_tenantId, title!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("title");
    }

    [Fact]
    public void TransitionTo_FromTodoToInProgress_ShouldSucceed()
    {
        // Arrange
        var task = WorkspaceTask.Create(_tenantId, "Task");

        // Act
        task.TransitionTo(WorkspaceTaskStatus.InProgress);

        // Assert
        task.Status.Should().Be(WorkspaceTaskStatus.InProgress);
    }

    [Fact]
    public void TransitionTo_Completed_ShouldSetCompletedAt()
    {
        // Arrange
        var task = WorkspaceTask.Create(_tenantId, "Task");

        // Act
        task.TransitionTo(WorkspaceTaskStatus.Completed);

        // Assert
        task.Status.Should().Be(WorkspaceTaskStatus.Completed);
        task.CompletedAt.Should().NotBeNull();
        task.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void TransitionTo_FromCompletedToInProgress_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var task = WorkspaceTask.Create(_tenantId, "Task");
        task.TransitionTo(WorkspaceTaskStatus.Completed);

        // Act
        var act = () => task.TransitionTo(WorkspaceTaskStatus.InProgress);

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void IsOverdue_WhenPastDueDateAndNotCompleted_ShouldReturnTrue()
    {
        // Arrange
        var task = WorkspaceTask.Create(_tenantId, "Task", dueDate: DateTime.UtcNow.AddDays(1));

        task.IsOverdue.Should().BeFalse();
    }

    [Fact]
    public void AddTag_ShouldNormalizeTags()
    {
        // Arrange
        var task = WorkspaceTask.Create(_tenantId, "Task");

        // Act
        task.AddTag("  Urgent  ");
        task.AddTag("URGENT");

        // Assert
        task.Tags.Should().ContainSingle().Which.Should().Be("urgent");
    }

    [Fact]
    public void RemoveTag_ShouldRemoveExistingTag()
    {
        // Arrange
        var task = WorkspaceTask.Create(_tenantId, "Task");
        task.AddTag("bug");
        task.AddTag("feature");

        // Act
        task.RemoveTag("bug");

        // Assert
        task.Tags.Should().ContainSingle().Which.Should().Be("feature");
    }
}
