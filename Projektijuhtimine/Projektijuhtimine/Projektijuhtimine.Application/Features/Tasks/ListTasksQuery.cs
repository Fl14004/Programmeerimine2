using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Tasks;
public class ListTasksQuery : IRequest<OperationResult<PagedResult<TaskItemDto>>> { public int Page { get; set; } = 1; public int PageSize { get; set; } = 10; public string? Title { get; set; }
    public int? ProjectId { get; set; }
    public int? ResponsibleUserId { get; set; }
    public bool? IsCompleted { get; set; }
    public bool? IsEmpty { get; set; }
    public decimal? MinEstimatedHours { get; set; }
    public decimal? MaxEstimatedHours { get; set; } }
