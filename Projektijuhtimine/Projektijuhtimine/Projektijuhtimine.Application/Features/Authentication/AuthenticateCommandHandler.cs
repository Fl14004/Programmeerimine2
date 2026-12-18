using System.Security.Claims;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Authentication;
using Projektijuhtimine.Application.Authentication.Jwt;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Authentication;
public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<AuthenticateResult>>
{
    private readonly IUserRepository _users;
    private readonly JwtTokenBuilder _tokens;
    public AuthenticateCommandHandler(IUserRepository users, JwtTokenBuilder tokens) { _users=users; _tokens=tokens; }
    public async Task<OperationResult<AuthenticateResult>> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return new OperationResult<AuthenticateResult>().AddError("E-post ja parool on kohustuslikud.");
        var user = await _users.Query.SingleOrDefaultAsync(x => x.Email == request.Email, cancellationToken);
        if (user == null || !PasswordHelper.Verify(request.Password, user.Password))
            return new OperationResult<AuthenticateResult>().AddError("Vale e-post või parool.");
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email)
        };
        if (user.IsAdmin) claims.Add(new Claim(ClaimTypes.Role, "Admin"));
        return new OperationResult<AuthenticateResult>(new AuthenticateResult
        {
            Token = _tokens.GenerateToken(claims.ToArray()),
            UserId = user.Id,
            Username = user.Username,
            IsAdmin = user.IsAdmin
        });
    }
}
