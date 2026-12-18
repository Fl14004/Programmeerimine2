using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Validation;

namespace Projektijuhtimine.Application.Features.Attachments;

public class SaveAttachmentCommand : IRequest<OperationResult<AttachmentDto>>
{
    public AttachmentDto Dto { get; set; } = new();
}

public class SaveAttachmentCommandHandler : IRequestHandler<SaveAttachmentCommand, OperationResult<AttachmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public SaveAttachmentCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult<AttachmentDto>> Handle(SaveAttachmentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var validation = AttachmentDtoValidator.Validate(dto);
        if (validation.HasErrors) return validation;
        if (dto is null) return new OperationResult<AttachmentDto>().AddError("Andmed puuduvad.");
        if (!await _unitOfWork.Tasks.Query.AnyAsync(x => x.Id == dto.TaskId, cancellationToken)) return new OperationResult<AttachmentDto>().AddPropertyError("TaskId", "Valitud ülesannet ei leitud.");
        if (!await _unitOfWork.Users.Query.AnyAsync(x => x.Id == dto.UserId, cancellationToken)) return new OperationResult<AttachmentDto>().AddPropertyError("UserId", "Valitud kasutajat ei leitud.");
        if (string.IsNullOrWhiteSpace(dto.FileName)) return new OperationResult<AttachmentDto>().AddPropertyError("FileName", "Faili nimi on kohustuslik.");
        if (string.IsNullOrWhiteSpace(dto.FilePath)) return new OperationResult<AttachmentDto>().AddPropertyError("FilePath", "Faili asukoht on kohustuslik.");
        Attachment? item;
        if (dto.Id > 0)
        {
            item = await _unitOfWork.Attachments.Query.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<AttachmentDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new Attachment();
            await _unitOfWork.Attachments.AddAsync(item, cancellationToken);
        }
                item.TaskId = dto.TaskId;
        item.FileName = dto.FileName;
        item.FilePath = dto.FilePath;
        item.UploadedAt = dto.UploadedAt;
        item.UserId = dto.UserId;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<AttachmentDto>(dto);
    }
}
