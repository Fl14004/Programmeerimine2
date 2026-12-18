using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Validation;

namespace Projektijuhtimine.Application.Features.WorkLogs;

public class SaveWorkLogCommand : IRequest<OperationResult<WorkLogDto>>
{
    public WorkLogDto Dto { get; set; } = new();
}

public class SaveWorkLogCommandHandler : IRequestHandler<SaveWorkLogCommand, OperationResult<WorkLogDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public SaveWorkLogCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult<WorkLogDto>> Handle(SaveWorkLogCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var validation = WorkLogDtoValidator.Validate(dto);
        if (validation.HasErrors) return validation;
        if (dto is null) return new OperationResult<WorkLogDto>().AddError("Andmed puuduvad.");
        if (!await _unitOfWork.Tasks.Query.AnyAsync(x => x.Id == dto.TaskId, cancellationToken)) return new OperationResult<WorkLogDto>().AddPropertyError("TaskId", "Valitud ülesannet ei leitud.");
        if (!await _unitOfWork.Users.Query.AnyAsync(x => x.Id == dto.UserId, cancellationToken)) return new OperationResult<WorkLogDto>().AddPropertyError("UserId", "Valitud kasutajat ei leitud.");
        if (dto.Hours <= 0) return new OperationResult<WorkLogDto>().AddPropertyError("Hours", "Tunnid peavad olema suuremad kui null.");
        WorkLog? item;
        if (dto.Id > 0)
        {
            item = await _unitOfWork.WorkLogs.Query.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<WorkLogDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new WorkLog();
            await _unitOfWork.WorkLogs.AddAsync(item, cancellationToken);
        }
                item.TaskId = dto.TaskId;
        item.Date = dto.Date;
        item.Hours = dto.Hours;
        item.UserId = dto.UserId;
        item.Description = dto.Description;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<WorkLogDto>(dto);
    }
}
