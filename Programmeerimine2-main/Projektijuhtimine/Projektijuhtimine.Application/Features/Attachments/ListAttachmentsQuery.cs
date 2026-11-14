using MediatR;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Attachments;
public class ListAttachmentsQuery : IRequest<OperationResult<PagedResult<AttachmentItemDto>>> { public int Page { get; set; } = 1; public int PageSize { get; set; } = 10; }
