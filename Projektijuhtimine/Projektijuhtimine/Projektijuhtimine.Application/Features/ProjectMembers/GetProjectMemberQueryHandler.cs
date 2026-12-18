using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.ProjectMembers;
public class GetProjectMemberQueryHandler : IRequestHandler<GetProjectMemberQuery, OperationResult<ProjectMemberDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetProjectMemberQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<ProjectMemberDto>> Handle(GetProjectMemberQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<ProjectMemberDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<ProjectMemberDto>(await _unitOfWork.ProjectMembers.Query.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new ProjectMemberDto { Id = x.Id, ProjectId = x.ProjectId, UserId = x.UserId }).FirstOrDefaultAsync(cancellationToken));
    }
}
