using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Attachments;
public class ListAttachmentsQueryHandler : IRequestHandler<ListAttachmentsQuery, OperationResult<PagedResult<AttachmentItemDto>>>
{
    private readonly ApplicationDbContext _db;
    public ListAttachmentsQueryHandler(ApplicationDbContext db) => _db = db;
    public async Task<OperationResult<PagedResult<AttachmentItemDto>>> Handle(ListAttachmentsQuery request, CancellationToken cancellationToken)
    {
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<AttachmentItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        return new OperationResult<PagedResult<AttachmentItemDto>>(await _db.Attachments.AsNoTracking().OrderBy(x => x.Id).Select(x => new AttachmentItemDto { Id = x.Id, TaskId = x.TaskId, FileName = x.FileName, FilePath = x.FilePath, UploadedAt = x.UploadedAt, UserId = x.UserId }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
