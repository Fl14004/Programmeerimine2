using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.ProjectMembers;
public class GetProjectMemberQueryHandler : IRequestHandler<GetProjectMemberQuery, OperationResult<ProjectMemberDto>>
{
    private readonly ApplicationDbContext _db;
    public GetProjectMemberQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<ProjectMemberDto>> Handle(GetProjectMemberQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<ProjectMemberDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<ProjectMemberDto>(await _db.ProjectMembers.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new ProjectMemberDto { Id = x.Id, ProjectId = x.ProjectId, UserId = x.UserId }).FirstOrDefaultAsync(cancellationToken));
    }
}
