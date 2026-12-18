using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Users;
public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ListUsersQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<UserItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
    {
        if (request.Page < 1) return new OperationResult<PagedResult<UserItemDto>>().AddPropertyError("Page", "Lehekülg peab olema vähemalt 1.");
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<UserItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        var q = _unitOfWork.Users.Query.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Username)) q = q.Where(x => x.Username.Contains(request.Username));
        if (!string.IsNullOrWhiteSpace(request.Email)) q = q.Where(x => x.Email.Contains(request.Email));
        if (request.IsAdmin.HasValue) q = q.Where(x => x.IsAdmin == request.IsAdmin.Value);
        return new OperationResult<PagedResult<UserItemDto>>(await q.OrderBy(x => x.Id).Select(x => new UserItemDto { Id = x.Id, Username = x.Username, Email = x.Email, IsAdmin = x.IsAdmin }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
