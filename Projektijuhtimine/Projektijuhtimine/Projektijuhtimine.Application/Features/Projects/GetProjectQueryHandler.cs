using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Projects;
public class GetProjectQueryHandler : IRequestHandler<GetProjectQuery, OperationResult<ProjectDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetProjectQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<ProjectDto>> Handle(GetProjectQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<ProjectDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<ProjectDto>(await _unitOfWork.Projects.Query.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new ProjectDto { Id = x.Id, Name = x.Name, StartDate = x.StartDate, Deadline = x.Deadline, Budget = x.Budget, HourlyRate = x.HourlyRate }).FirstOrDefaultAsync(cancellationToken));
    }
}
