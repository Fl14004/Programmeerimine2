using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Projects;
public class ListProjectsQueryHandler : IRequestHandler<ListProjectsQuery, OperationResult<PagedResult<ProjectItemDto>>>
{
    private readonly ApplicationDbContext _db;
    public ListProjectsQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<PagedResult<ProjectItemDto>>> Handle(ListProjectsQuery request, CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<ProjectItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        return new OperationResult<PagedResult<ProjectItemDto>>(await _db.Projects.AsNoTracking().OrderBy(x => x.Id).Select(x => new ProjectItemDto { Id = x.Id, Name = x.Name, StartDate = x.StartDate, Deadline = x.Deadline, Budget = x.Budget, HourlyRate = x.HourlyRate }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
