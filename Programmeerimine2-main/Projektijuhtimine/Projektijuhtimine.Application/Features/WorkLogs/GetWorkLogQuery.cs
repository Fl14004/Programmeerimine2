using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.WorkLogs;
public class GetWorkLogQuery : IRequest<OperationResult<WorkLogDto>> { public int Id { get; set; } }
