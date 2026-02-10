using WorkspaceHub.Domain.Common;
using WorkspaceHub.Domain.Events;

namespace WorkspaceHub.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? ContactEmail { get; private set; }
    public TenantPlan Plan { get; private set; } = TenantPlan.Free;

    private readonly List<WorkspaceTask> _tasks = new();
    public IReadOnlyCollection<WorkspaceTask> Tasks => _tasks.AsReadOnly();

    private readonly List<User> _users = new();
    public IReadOnlyCollection<User> Users => _users.AsReadOnly();

    private Tenant() { }

    public static Tenant Create(string name, string contactEmail, TenantPlan plan = TenantPlan.Free)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tenant name is required.", nameof(name));

        var tenant = new Tenant
        {
            Name = name.Trim(),
            Slug = GenerateSlug(name),
            ContactEmail = contactEmail,
            Plan = plan,
            IsActive = true
        };

        tenant.AddDomainEvent(new TenantCreatedEvent(tenant.Id, tenant.Name));

        return tenant;
    }

    public void UpdateDetails(string name, string? description, string? contactEmail)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tenant name is required.", nameof(name));

        Name = name.Trim();
        Slug = GenerateSlug(name);
        Description = description;
        ContactEmail = contactEmail;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new TenantDeactivatedEvent(Id, Name));
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePlan(TenantPlan newPlan)
    {
        Plan = newPlan;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string GenerateSlug(string name)
    {
        return name.Trim()
            .ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("_", "-");
    }
}

public enum TenantPlan
{
    Free = 0,
    Starter = 1,
    Professional = 2,
    Enterprise = 3
}
