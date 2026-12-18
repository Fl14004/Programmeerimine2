using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Validation;
public static class ProjectDtoValidator
{
    public static OperationResult<ProjectDto> Validate(ProjectDto? dto)
    {
        var result = new OperationResult<ProjectDto>();
        if (dto == null) return result.AddError("Andmed puuduvad.");
        if (string.IsNullOrWhiteSpace(dto.Name)) result.AddPropertyError("Name", "Projekti nimi on kohustuslik.");
        if (dto.Deadline < dto.StartDate) result.AddPropertyError("Deadline", "Tähtaeg ei saa olla alguskuupäevast varasem.");
        if (dto.Budget < 0) result.AddPropertyError("Budget", "Eelarve ei saa olla negatiivne.");
        if (dto.HourlyRate < 0) result.AddPropertyError("HourlyRate", "Tunnihind ei saa olla negatiivne.");
        return result;
    }
}
