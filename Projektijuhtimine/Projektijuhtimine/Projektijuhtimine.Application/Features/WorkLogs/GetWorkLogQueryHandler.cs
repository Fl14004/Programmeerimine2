using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.WorkLogs;
public class GetWorkLogQueryHandler : IRequestHandler<GetWorkLogQuery, OperationResult<WorkLogDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetWorkLogQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<WorkLogDto>> Handle(GetWorkLogQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<WorkLogDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<WorkLogDto>(await _unitOfWork.WorkLogs.Query.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new WorkLogDto { Id = x.Id, TaskId = x.TaskId, Date = x.Date, Hours = x.Hours, UserId = x.UserId, Description = x.Description }).FirstOrDefaultAsync(cancellationToken));
    }
}
