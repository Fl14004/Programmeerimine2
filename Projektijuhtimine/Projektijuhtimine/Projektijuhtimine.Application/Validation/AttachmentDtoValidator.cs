using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Validation;
public static class AttachmentDtoValidator
{
    public static OperationResult<AttachmentDto> Validate(AttachmentDto? dto)
    {
        var result = new OperationResult<AttachmentDto>();
        if (dto == null) return result.AddError("Andmed puuduvad.");
        if (dto.TaskId <= 0) result.AddPropertyError("TaskId", "Ülesanne peab olema valitud.");
        if (dto.UserId <= 0) result.AddPropertyError("UserId", "Kasutaja peab olema valitud.");
        if (string.IsNullOrWhiteSpace(dto.FileName)) result.AddPropertyError("FileName", "Faili nimi on kohustuslik.");
        if (string.IsNullOrWhiteSpace(dto.FilePath)) result.AddPropertyError("FilePath", "Faili asukoht on kohustuslik.");
        return result;
    }
}
