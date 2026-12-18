using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.ProjectMembers;
public class ListProjectMembersQueryHandler : IRequestHandler<ListProjectMembersQuery, OperationResult<PagedResult<ProjectMemberItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ListProjectMembersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<ProjectMemberItemDto>>> Handle(ListProjectMembersQuery request, CancellationToken cancellationToken)
    {
        if (request.Page < 1) return new OperationResult<PagedResult<ProjectMemberItemDto>>().AddPropertyError("Page", "Lehekülg peab olema vähemalt 1.");
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<ProjectMemberItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        if ((request.ProjectId.HasValue && request.ProjectId.Value <= 0) || (request.UserId.HasValue && request.UserId.Value <= 0)) return new OperationResult<PagedResult<ProjectMemberItemDto>>(PagedResult<ProjectMemberItemDto>.Empty());
        var q = _unitOfWork.ProjectMembers.Query.AsNoTracking();
        if (request.ProjectId.HasValue) q = q.Where(x => x.ProjectId == request.ProjectId.Value);
        if (request.UserId.HasValue) q = q.Where(x => x.UserId == request.UserId.Value);
        return new OperationResult<PagedResult<ProjectMemberItemDto>>(await q.OrderBy(x => x.Id).Select(x => new ProjectMemberItemDto { Id = x.Id, ProjectId = x.ProjectId, UserId = x.UserId }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
