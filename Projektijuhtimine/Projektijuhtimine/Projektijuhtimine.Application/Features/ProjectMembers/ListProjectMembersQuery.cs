using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.ProjectMembers;
public class ListProjectMembersQuery : IRequest<OperationResult<PagedResult<ProjectMemberItemDto>>> { public int Page { get; set; } = 1; public int PageSize { get; set; } = 10; public int? ProjectId { get; set; }
    public int? UserId { get; set; } }
