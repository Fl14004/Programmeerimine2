using MediatR;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Authentication;
public class AuthenticateCommand : IRequest<OperationResult<AuthenticateResult>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
public class AuthenticateResult
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
}
