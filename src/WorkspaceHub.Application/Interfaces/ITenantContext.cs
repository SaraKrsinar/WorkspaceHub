namespace WorkspaceHub.Application.Interfaces;


public interface ITenantContext
{
    Guid TenantId { get; }
    bool IsResolved { get; }
}
