using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Users;
public class ListUsersQuery : IRequest<OperationResult<PagedResult<UserItemDto>>> { public int Page { get; set; } = 1; public int PageSize { get; set; } = 10; public string? Username { get; set; }
    public string? Email { get; set; }
    public bool? IsAdmin { get; set; } }
