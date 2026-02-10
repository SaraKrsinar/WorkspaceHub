using WorkspaceHub.Domain.Common;

namespace WorkspaceHub.Domain.Events;


public sealed class TenantCreatedEvent : DomainEvent
{
    public Guid TenantId { get; }
    public string TenantName { get; }

    public TenantCreatedEvent(Guid tenantId, string tenantName)
    {
        TenantId = tenantId;
        TenantName = tenantName;
    }
}
