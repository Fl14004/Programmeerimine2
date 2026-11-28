using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Tasks;
public class ListTasksQueryHandler : IRequestHandler<ListTasksQuery, OperationResult<PagedResult<TaskItemDto>>>
{
    private readonly ApplicationDbContext _db;
    public ListTasksQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<PagedResult<TaskItemDto>>> Handle(ListTasksQuery request, CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<TaskItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        return new OperationResult<PagedResult<TaskItemDto>>(await _db.Tasks.AsNoTracking().OrderBy(x => x.Id).Select(x => new TaskItemDto { Id = x.Id, Title = x.Title, ProjectId = x.ProjectId, StartDate = x.StartDate, EstimatedHours = x.EstimatedHours, FixedPrice = x.FixedPrice, ResponsibleUserId = x.ResponsibleUserId, Description = x.Description, IsCompleted = x.IsCompleted }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
