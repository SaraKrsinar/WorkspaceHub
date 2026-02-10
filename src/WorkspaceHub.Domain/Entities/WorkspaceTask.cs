using WorkspaceHub.Domain.Common;

namespace WorkspaceHub.Domain.Entities;

public class WorkspaceTask : TenantEntity
{
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; } = TaskPriority.Medium;
    public WorkspaceTaskStatus Status { get; private set; } = WorkspaceTaskStatus.Todo;
    public DateTime? DueDate { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public Guid? AssignedToId { get; private set; }
    public User? AssignedTo { get; private set; }

    public IReadOnlyCollection<string> Tags => _tags.AsReadOnly();
    private readonly List<string> _tags = new();

    private WorkspaceTask() { }

    public static WorkspaceTask Create(
        Guid tenantId,
        string title,
        string? description = null,
        TaskPriority priority = TaskPriority.Medium,
        DateTime? dueDate = null,
        Guid? assignedToId = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title is required.", nameof(title));

        if (dueDate.HasValue && dueDate.Value.Date < DateTime.UtcNow.Date)
            throw new ArgumentException("Due date cannot be in the past.", nameof(dueDate));

        return new WorkspaceTask
        {
            TenantId = tenantId,
            Title = title.Trim(),
            Description = description?.Trim(),
            Priority = priority,
            Status = WorkspaceTaskStatus.Todo,
            DueDate = dueDate,
            AssignedToId = assignedToId
        };
    }

    public void UpdateDetails(string title, string? description, TaskPriority priority, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title is required.", nameof(title));

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AssignTo(Guid? userId)
    {
        AssignedToId = userId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void TransitionTo(WorkspaceTaskStatus newStatus)
    {
        if (Status == WorkspaceTaskStatus.Completed && newStatus != WorkspaceTaskStatus.Todo)
            throw new InvalidOperationException("Completed tasks can only be reopened (moved to Todo).");

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        if (newStatus == WorkspaceTaskStatus.Completed)
            CompletedAt = DateTime.UtcNow;
        else
            CompletedAt = null;
    }

    public void AddTag(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return;

        var normalizedTag = tag.Trim().ToLowerInvariant();
        if (!_tags.Contains(normalizedTag))
        {
            _tags.Add(normalizedTag);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemoveTag(string tag)
    {
        var normalizedTag = tag.Trim().ToLowerInvariant();
        if (_tags.Remove(normalizedTag))
            UpdatedAt = DateTime.UtcNow;
    }

    public bool IsOverdue =>
        DueDate.HasValue &&
        DueDate.Value.Date < DateTime.UtcNow.Date &&
        Status != WorkspaceTaskStatus.Completed;
}

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public enum WorkspaceTaskStatus
{
    Todo = 0,
    InProgress = 1,
    InReview = 2,
    Completed = 3
}
