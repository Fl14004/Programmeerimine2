using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.WorkLogs;
public class GetWorkLogQueryHandler : IRequestHandler<GetWorkLogQuery, OperationResult<WorkLogDto>>
{
    private readonly ApplicationDbContext _db;
    public GetWorkLogQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<WorkLogDto>> Handle(GetWorkLogQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<WorkLogDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<WorkLogDto>(await _db.WorkLogs.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new WorkLogDto { Id = x.Id, TaskId = x.TaskId, Date = x.Date, Hours = x.Hours, UserId = x.UserId, Description = x.Description }).FirstOrDefaultAsync(cancellationToken));
    }
}
