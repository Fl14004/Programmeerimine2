using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Validation;
public static class ProjectMemberDtoValidator
{
    public static OperationResult<ProjectMemberDto> Validate(ProjectMemberDto? dto)
    {
        var result = new OperationResult<ProjectMemberDto>();
        if (dto == null) return result.AddError("Andmed puuduvad.");
        if (dto.ProjectId <= 0) result.AddPropertyError("ProjectId", "Projekt peab olema valitud.");
        if (dto.UserId <= 0) result.AddPropertyError("UserId", "Kasutaja peab olema valitud.");
        return result;
    }
}
