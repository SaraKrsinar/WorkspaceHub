using MediatR;
using WorkspaceHub.Application.DTOs;
using WorkspaceHub.Application.Interfaces;
using WorkspaceHub.Domain.Entities;

namespace WorkspaceHub.Application.Features.Tenants.Commands;


public record CreateTenantCommand : IRequest<TenantDto>
{
    public string Name { get; init; } = string.Empty;
    public string ContactEmail { get; init; } = string.Empty;
    public string Plan { get; init; } = "Free";
}

public class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommand, TenantDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMessageBus _messageBus;

    public CreateTenantCommandHandler(IApplicationDbContext context, IMessageBus messageBus)
    {
        _context = context;
        _messageBus = messageBus;
    }

    public async Task<TenantDto> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var plan = Enum.TryParse<TenantPlan>(request.Plan, true, out var p)
            ? p
            : TenantPlan.Free;

        var tenant = Tenant.Create(request.Name, request.ContactEmail, plan);

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync(cancellationToken);

        await _messageBus.PublishAsync(
            new { tenant.Id, tenant.Name, Event = "TenantCreated" },
            "tenant-events",
            cancellationToken);

        return TenantDto.FromEntity(tenant);
    }
}
