using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Validation;
public static class TaskDtoValidator
{
    public static OperationResult<TaskDto> Validate(TaskDto? dto)
    {
        var result = new OperationResult<TaskDto>();
        if (dto == null) return result.AddError("Andmed puuduvad.");
        if (string.IsNullOrWhiteSpace(dto.Title)) result.AddPropertyError("Title", "Ülesande pealkiri on kohustuslik.");
        if (dto.ProjectId <= 0) result.AddPropertyError("ProjectId", "Projekt peab olema valitud.");
        if (dto.ResponsibleUserId <= 0) result.AddPropertyError("ResponsibleUserId", "Vastutav kasutaja peab olema valitud.");
        if (dto.EstimatedHours < 0) result.AddPropertyError("EstimatedHours", "Hinnangulised tunnid ei saa olla negatiivsed.");
        if (dto.FixedPrice < 0) result.AddPropertyError("FixedPrice", "Fikseeritud hind ei saa olla negatiivne.");
        return result;
    }
}
