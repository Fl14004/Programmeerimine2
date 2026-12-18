using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.WorkLogs;
public class ListWorkLogsQueryHandler : IRequestHandler<ListWorkLogsQuery, OperationResult<PagedResult<WorkLogItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ListWorkLogsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<WorkLogItemDto>>> Handle(ListWorkLogsQuery request, CancellationToken cancellationToken)
    {
        if (request.Page < 1) return new OperationResult<PagedResult<WorkLogItemDto>>().AddPropertyError("Page", "Lehekülg peab olema vähemalt 1.");
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<WorkLogItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        if (request.DateFrom > request.DateTo || request.MinHours > request.MaxHours) return new OperationResult<PagedResult<WorkLogItemDto>>(PagedResult<WorkLogItemDto>.Empty());
        if ((request.TaskId.HasValue && request.TaskId.Value <= 0) || (request.UserId.HasValue && request.UserId.Value <= 0)) return new OperationResult<PagedResult<WorkLogItemDto>>(PagedResult<WorkLogItemDto>.Empty());
        var q = _unitOfWork.WorkLogs.Query.AsNoTracking();
        if (request.TaskId.HasValue) q = q.Where(x => x.TaskId == request.TaskId.Value);
        if (request.UserId.HasValue) q = q.Where(x => x.UserId == request.UserId.Value);
        if (request.DateFrom.HasValue) q = q.Where(x => x.Date >= request.DateFrom.Value);
        if (request.DateTo.HasValue) q = q.Where(x => x.Date <= request.DateTo.Value);
        if (request.MinHours.HasValue) q = q.Where(x => x.Hours >= request.MinHours.Value);
        if (request.MaxHours.HasValue) q = q.Where(x => x.Hours <= request.MaxHours.Value);
        return new OperationResult<PagedResult<WorkLogItemDto>>(await q.OrderBy(x => x.Id).Select(x => new WorkLogItemDto { Id = x.Id, TaskId = x.TaskId, Date = x.Date, Hours = x.Hours, UserId = x.UserId, Description = x.Description }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
