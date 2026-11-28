using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Users;
public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserItemDto>>>
{
    private readonly ApplicationDbContext _db;
    public ListUsersQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<PagedResult<UserItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<UserItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        return new OperationResult<PagedResult<UserItemDto>>(await _db.Users.AsNoTracking().OrderBy(x => x.Id).Select(x => new UserItemDto { Id = x.Id, Username = x.Username, Email = x.Email }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
