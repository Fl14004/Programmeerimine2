using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Tasks;
public class GetTaskQueryHandler : IRequestHandler<GetTaskQuery, OperationResult<TaskDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetTaskQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<TaskDto>> Handle(GetTaskQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<TaskDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<TaskDto>(await _unitOfWork.Tasks.Query.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new TaskDto { Id = x.Id, Title = x.Title, ProjectId = x.ProjectId, StartDate = x.StartDate, EstimatedHours = x.EstimatedHours, FixedPrice = x.FixedPrice, ResponsibleUserId = x.ResponsibleUserId, Description = x.Description, IsCompleted = x.IsCompleted }).FirstOrDefaultAsync(cancellationToken));
    }
}
