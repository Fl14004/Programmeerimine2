using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Validation;

namespace Projektijuhtimine.Application.Features.Tasks;

public class SaveTaskCommand : IRequest<OperationResult<TaskDto>>
{
    public TaskDto Dto { get; set; } = new();
}

public class SaveTaskCommandHandler : IRequestHandler<SaveTaskCommand, OperationResult<TaskDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public SaveTaskCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult<TaskDto>> Handle(SaveTaskCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var validation = TaskDtoValidator.Validate(dto);
        if (validation.HasErrors) return validation;
        if (dto is null) return new OperationResult<TaskDto>().AddError("Andmed puuduvad.");
        if (string.IsNullOrWhiteSpace(dto.Title)) return new OperationResult<TaskDto>().AddPropertyError("Title", "Ülesande pealkiri on kohustuslik.");
        if (!await _unitOfWork.Projects.Query.AnyAsync(x => x.Id == dto.ProjectId, cancellationToken)) return new OperationResult<TaskDto>().AddPropertyError("ProjectId", "Valitud projekti ei leitud.");
        if (!await _unitOfWork.Users.Query.AnyAsync(x => x.Id == dto.ResponsibleUserId, cancellationToken)) return new OperationResult<TaskDto>().AddPropertyError("ResponsibleUserId", "Valitud kasutajat ei leitud.");
        ProjectTask? item;
        if (dto.Id > 0)
        {
            item = await _unitOfWork.Tasks.Query.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<TaskDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new ProjectTask();
            await _unitOfWork.Tasks.AddAsync(item, cancellationToken);
        }
                item.Title = dto.Title;
        item.ProjectId = dto.ProjectId;
        item.StartDate = dto.StartDate;
        item.EstimatedHours = dto.EstimatedHours;
        item.FixedPrice = dto.FixedPrice;
        item.ResponsibleUserId = dto.ResponsibleUserId;
        item.Description = dto.Description;
        item.IsCompleted = dto.IsCompleted;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<TaskDto>(dto);
    }
}
