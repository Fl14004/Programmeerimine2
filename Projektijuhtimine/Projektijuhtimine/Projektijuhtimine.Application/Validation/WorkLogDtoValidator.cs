using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Validation;
public static class WorkLogDtoValidator
{
    public static OperationResult<WorkLogDto> Validate(WorkLogDto? dto)
    {
        var result = new OperationResult<WorkLogDto>();
        if (dto == null) return result.AddError("Andmed puuduvad.");
        if (dto.TaskId <= 0) result.AddPropertyError("TaskId", "Ülesanne peab olema valitud.");
        if (dto.UserId <= 0) result.AddPropertyError("UserId", "Kasutaja peab olema valitud.");
        if (dto.Hours <= 0) result.AddPropertyError("Hours", "Tunnid peavad olema suuremad kui null.");
        if (string.IsNullOrWhiteSpace(dto.Description)) result.AddPropertyError("Description", "Kirjeldus on kohustuslik.");
        return result;
    }
}
