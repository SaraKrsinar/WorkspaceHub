using WorkspaceHub.Domain.Common;

namespace WorkspaceHub.Domain.Events;

public sealed class TenantDeactivatedEvent : DomainEvent
{
    public Guid TenantId { get; }
    public string TenantName { get; }

    public TenantDeactivatedEvent(Guid tenantId, string tenantName)
    {
        TenantId = tenantId;
        TenantName = tenantName;
    }
}
