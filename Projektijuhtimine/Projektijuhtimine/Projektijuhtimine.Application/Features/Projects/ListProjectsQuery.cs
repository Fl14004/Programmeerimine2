using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Projects;
public class ListProjectsQuery : IRequest<OperationResult<PagedResult<ProjectItemDto>>> { public int Page { get; set; } = 1; public int PageSize { get; set; } = 10; public string? Name { get; set; }
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public decimal? MinBudget { get; set; }
    public decimal? MaxBudget { get; set; } }
