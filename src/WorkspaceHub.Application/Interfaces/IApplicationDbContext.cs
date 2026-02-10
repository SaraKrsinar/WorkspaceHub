using Microsoft.EntityFrameworkCore;
using WorkspaceHub.Domain.Entities;

namespace WorkspaceHub.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<User> Users { get; }
    DbSet<WorkspaceTask> WorkspaceTasks { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
