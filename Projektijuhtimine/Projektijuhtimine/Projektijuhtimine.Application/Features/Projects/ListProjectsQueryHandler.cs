using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Projects;
public class ListProjectsQueryHandler : IRequestHandler<ListProjectsQuery, OperationResult<PagedResult<ProjectItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ListProjectsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<ProjectItemDto>>> Handle(ListProjectsQuery request, CancellationToken cancellationToken)
    {
        if (request.Page < 1) return new OperationResult<PagedResult<ProjectItemDto>>().AddPropertyError("Page", "Lehekülg peab olema vähemalt 1.");
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<ProjectItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        if (request.StartDateFrom > request.StartDateTo || request.MinBudget > request.MaxBudget) return new OperationResult<PagedResult<ProjectItemDto>>(PagedResult<ProjectItemDto>.Empty());
        if (request.MinBudget < 0 || request.MaxBudget < 0) return new OperationResult<PagedResult<ProjectItemDto>>(PagedResult<ProjectItemDto>.Empty());
        var q = _unitOfWork.Projects.Query.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Name)) q = q.Where(x => x.Name.Contains(request.Name));
        if (request.StartDateFrom.HasValue) q = q.Where(x => x.StartDate >= request.StartDateFrom.Value);
        if (request.StartDateTo.HasValue) q = q.Where(x => x.StartDate <= request.StartDateTo.Value);
        if (request.MinBudget.HasValue) q = q.Where(x => x.Budget >= request.MinBudget.Value);
        if (request.MaxBudget.HasValue) q = q.Where(x => x.Budget <= request.MaxBudget.Value);
        return new OperationResult<PagedResult<ProjectItemDto>>(await q.OrderBy(x => x.Id).Select(x => new ProjectItemDto { Id = x.Id, Name = x.Name, StartDate = x.StartDate, Deadline = x.Deadline, Budget = x.Budget, HourlyRate = x.HourlyRate }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
