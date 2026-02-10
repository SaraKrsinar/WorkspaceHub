using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkspaceHub.Application.Common;
using WorkspaceHub.Application.DTOs;
using WorkspaceHub.Application.Interfaces;

namespace WorkspaceHub.Application.Features.Tasks.Queries;

public record GetTasksQuery : IRequest<PagedResult<WorkspaceTaskDto>>
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? StatusFilter { get; init; }
    public string? SearchTerm { get; init; }
}

public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, PagedResult<WorkspaceTaskDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICacheService _cacheService;

    public GetTasksQueryHandler(
        IApplicationDbContext context,
        ITenantContext tenantContext,
        ICacheService cacheService)
    {
        _context = context;
        _tenantContext = tenantContext;
        _cacheService = cacheService;
    }

    public async Task<PagedResult<WorkspaceTaskDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"tasks:tenant:{_tenantContext.TenantId}:p{request.Page}:s{request.PageSize}" +
                       $":status:{request.StatusFilter ?? "all"}:q:{request.SearchTerm ?? "none"}";

        var cached = await _cacheService.GetAsync<PagedResult<WorkspaceTaskDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var query = _context.WorkspaceTasks
            .Include(t => t.AssignedTo)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.StatusFilter) &&
            Enum.TryParse<Domain.Entities.WorkspaceTaskStatus>(request.StatusFilter, true, out var status))
        {
            query = query.Where(t => t.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(term) ||
                (t.Description != null && t.Description.ToLower().Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => WorkspaceTaskDto.FromEntity(t))
            .ToListAsync(cancellationToken);

        var result = new PagedResult<WorkspaceTaskDto>(items, totalCount, request.Page, request.PageSize);

        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);

        return result;
    }
}
