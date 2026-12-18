using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Tasks;
public class ListTasksQueryHandler : IRequestHandler<ListTasksQuery, OperationResult<PagedResult<TaskItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ListTasksQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<TaskItemDto>>> Handle(ListTasksQuery request, CancellationToken cancellationToken)
    {
        if (request.Page < 1) return new OperationResult<PagedResult<TaskItemDto>>().AddPropertyError("Page", "Lehekülg peab olema vähemalt 1.");
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<TaskItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        if (request.MinEstimatedHours > request.MaxEstimatedHours) return new OperationResult<PagedResult<TaskItemDto>>(PagedResult<TaskItemDto>.Empty());
        if ((request.ProjectId.HasValue && request.ProjectId.Value <= 0) || (request.ResponsibleUserId.HasValue && request.ResponsibleUserId.Value <= 0)) return new OperationResult<PagedResult<TaskItemDto>>(PagedResult<TaskItemDto>.Empty());
        var q = _unitOfWork.Tasks.Query.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Title)) q = q.Where(x => x.Title.Contains(request.Title));
        if (request.ProjectId.HasValue) q = q.Where(x => x.ProjectId == request.ProjectId.Value);
        if (request.ResponsibleUserId.HasValue) q = q.Where(x => x.ResponsibleUserId == request.ResponsibleUserId.Value);
        if (request.IsCompleted.HasValue) q = q.Where(x => x.IsCompleted == request.IsCompleted.Value);
        if (request.IsEmpty == true) q = q.Where(x => x.Description == null || x.Description == "");
        if (request.IsEmpty == false) q = q.Where(x => x.Description != null && x.Description != "");
        if (request.MinEstimatedHours.HasValue) q = q.Where(x => x.EstimatedHours >= request.MinEstimatedHours.Value);
        if (request.MaxEstimatedHours.HasValue) q = q.Where(x => x.EstimatedHours <= request.MaxEstimatedHours.Value);
        return new OperationResult<PagedResult<TaskItemDto>>(await q.OrderBy(x => x.Id).Select(x => new TaskItemDto { Id = x.Id, Title = x.Title, ProjectId = x.ProjectId, StartDate = x.StartDate, EstimatedHours = x.EstimatedHours, FixedPrice = x.FixedPrice, ResponsibleUserId = x.ResponsibleUserId, Description = x.Description, IsCompleted = x.IsCompleted }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
