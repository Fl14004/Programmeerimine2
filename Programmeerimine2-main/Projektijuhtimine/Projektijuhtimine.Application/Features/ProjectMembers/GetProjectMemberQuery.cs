using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.ProjectMembers;
public class GetProjectMemberQuery : IRequest<OperationResult<ProjectMemberDto>> { public int Id { get; set; } }
