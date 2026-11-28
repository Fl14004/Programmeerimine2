using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.ProjectMembers;
public class ListProjectMembersQueryHandler : IRequestHandler<ListProjectMembersQuery, OperationResult<PagedResult<ProjectMemberItemDto>>>
{
    private readonly ApplicationDbContext _db;
    public ListProjectMembersQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<PagedResult<ProjectMemberItemDto>>> Handle(ListProjectMembersQuery request, CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<ProjectMemberItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        return new OperationResult<PagedResult<ProjectMemberItemDto>>(await _db.ProjectMembers.AsNoTracking().OrderBy(x => x.Id).Select(x => new ProjectMemberItemDto { Id = x.Id, ProjectId = x.ProjectId, UserId = x.UserId }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
