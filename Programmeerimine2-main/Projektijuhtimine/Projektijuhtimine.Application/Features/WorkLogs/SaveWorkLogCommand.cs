using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.WorkLogs;

public class SaveWorkLogCommand : IRequest<OperationResult<WorkLogDto>>
{
    public WorkLogDto Dto { get; set; } = new();
}

public class SaveWorkLogCommandHandler : IRequestHandler<SaveWorkLogCommand, OperationResult<WorkLogDto>>
{
    private readonly ApplicationDbContext _db;
    public SaveWorkLogCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<WorkLogDto>> Handle(SaveWorkLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto is null) return new OperationResult<WorkLogDto>().AddError("Andmed puuduvad.");
        if (!await _db.Tasks.AnyAsync(x => x.Id == dto.TaskId, cancellationToken)) return new OperationResult<WorkLogDto>().AddPropertyError("TaskId", "Valitud ülesannet ei leitud.");
        if (!await _db.Users.AnyAsync(x => x.Id == dto.UserId, cancellationToken)) return new OperationResult<WorkLogDto>().AddPropertyError("UserId", "Valitud kasutajat ei leitud.");
        if (dto.Hours <= 0) return new OperationResult<WorkLogDto>().AddPropertyError("Hours", "Tunnid peavad olema suuremad kui null.");
        WorkLog? item;
        if (dto.Id > 0)
        {
            item = await _db.Set<WorkLog>().FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<WorkLogDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new WorkLog();
            _db.Set<WorkLog>().Add(item);
        }
                item.TaskId = dto.TaskId;
        item.Date = dto.Date;
        item.Hours = dto.Hours;
        item.UserId = dto.UserId;
        item.Description = dto.Description;
        await _db.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<WorkLogDto>(dto);
    }
}
