using WorkspaceHub.Domain.Common;

namespace WorkspaceHub.Domain.Entities;

public class User : TenantEntity
{
    public string ExternalId { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public UserRole Role { get; private set; } = UserRole.User;
    public bool IsActive { get; private set; } = true;
    public DateTime? LastLoginAt { get; private set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    private readonly List<WorkspaceTask> _assignedTasks = new();
    public IReadOnlyCollection<WorkspaceTask> AssignedTasks => _assignedTasks.AsReadOnly();

    private User() { }

    public static User Create(
        Guid tenantId,
        string externalId,
        string email,
        string firstName,
        string lastName,
        UserRole role = UserRole.User)
    {
        if (string.IsNullOrWhiteSpace(externalId))
            throw new ArgumentException("External identity provider ID is required.", nameof(externalId));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        return new User
        {
            TenantId = tenantId,
            ExternalId = externalId,
            Email = email.Trim().ToLowerInvariant(),
            FirstName = firstName?.Trim() ?? string.Empty,
            LastName = lastName?.Trim() ?? string.Empty,
            Role = role,
            IsActive = true
        };
    }

    public void UpdateProfile(string firstName, string lastName)
    {
        FirstName = firstName?.Trim() ?? string.Empty;
        LastName = lastName?.Trim() ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeRole(UserRole newRole)
    {
        Role = newRole;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum UserRole
{
    User = 0,
    Admin = 1
}
