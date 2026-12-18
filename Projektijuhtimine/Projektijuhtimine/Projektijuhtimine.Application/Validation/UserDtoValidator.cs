using System.ComponentModel.DataAnnotations;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Validation;
public static class UserDtoValidator
{
    public static OperationResult<UserDto> Validate(UserDto? dto)
    {
        var result = new OperationResult<UserDto>();
        if (dto == null) return result.AddError("Andmed puuduvad.");
        if (string.IsNullOrWhiteSpace(dto.Username)) result.AddPropertyError("Username", "Kasutajanimi on kohustuslik.");
        if (string.IsNullOrWhiteSpace(dto.Email) || !new EmailAddressAttribute().IsValid(dto.Email)) result.AddPropertyError("Email", "Sisesta korrektne e-posti aadress.");
        return result;
    }
}
