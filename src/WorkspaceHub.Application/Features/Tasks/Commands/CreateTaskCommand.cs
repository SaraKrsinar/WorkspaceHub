using MediatR;
using WorkspaceHub.Application.DTOs;
using WorkspaceHub.Application.Interfaces;
using WorkspaceHub.Domain.Entities;

namespace WorkspaceHub.Application.Features.Tasks.Commands;

public record CreateTaskCommand : IRequest<WorkspaceTaskDto>
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Priority { get; init; } = "Medium";
    public DateTime? DueDate { get; init; }
    public Guid? AssignedToId { get; init; }
}

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, WorkspaceTaskDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICacheService _cacheService;

    public CreateTaskCommandHandler(
        IApplicationDbContext context,
        ITenantContext tenantContext,
        ICacheService cacheService)
    {
        _context = context;
        _tenantContext = tenantContext;
        _cacheService = cacheService;
    }

    public async Task<WorkspaceTaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var priority = Enum.TryParse<TaskPriority>(request.Priority, true, out var p)
            ? p
            : TaskPriority.Medium;

        var task = WorkspaceTask.Create(
            tenantId: _tenantContext.TenantId,
            title: request.Title,
            description: request.Description,
            priority: priority,
            dueDate: request.DueDate,
            assignedToId: request.AssignedToId);

        _context.WorkspaceTasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPrefixAsync(
            $"tasks:tenant:{_tenantContext.TenantId}", cancellationToken);

        return WorkspaceTaskDto.FromEntity(task);
    }
}
