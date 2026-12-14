using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.WorkLogs;
public class ListWorkLogsQueryHandler : IRequestHandler<ListWorkLogsQuery, OperationResult<PagedResult<WorkLogItemDto>>>
{
    private readonly ApplicationDbContext _db;
    public ListWorkLogsQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<PagedResult<WorkLogItemDto>>> Handle(ListWorkLogsQuery request, CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<WorkLogItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        return new OperationResult<PagedResult<WorkLogItemDto>>(await _db.WorkLogs.AsNoTracking().OrderBy(x => x.Id).Select(x => new WorkLogItemDto { Id = x.Id, TaskId = x.TaskId, Date = x.Date, Hours = x.Hours, UserId = x.UserId, Description = x.Description }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
