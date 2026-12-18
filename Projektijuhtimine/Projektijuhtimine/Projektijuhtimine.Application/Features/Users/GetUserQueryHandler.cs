using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Users;
public class GetUserQueryHandler : IRequestHandler<GetUserQuery, OperationResult<UserDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetUserQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<UserDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<UserDto>(await _unitOfWork.Users.Query.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new UserDto { Id = x.Id, Username = x.Username, Email = x.Email, IsAdmin = x.IsAdmin }).FirstOrDefaultAsync(cancellationToken));
    }
}
