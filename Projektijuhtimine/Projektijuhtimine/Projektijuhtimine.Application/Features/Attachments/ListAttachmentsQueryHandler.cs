using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Infrastructure.Paging;
namespace Projektijuhtimine.Application.Features.Attachments;
public class ListAttachmentsQueryHandler : IRequestHandler<ListAttachmentsQuery, OperationResult<PagedResult<AttachmentItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    public ListAttachmentsQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<PagedResult<AttachmentItemDto>>> Handle(ListAttachmentsQuery request, CancellationToken cancellationToken)
    {
        if (request.Page < 1) return new OperationResult<PagedResult<AttachmentItemDto>>().AddPropertyError("Page", "Lehekülg peab olema vähemalt 1.");
        if (request.PageSize < 1 || request.PageSize > 100) return new OperationResult<PagedResult<AttachmentItemDto>>().AddPropertyError("PageSize", "Lehe suurus peab olema 1 kuni 100.");
        if (request.UploadedFrom > request.UploadedTo) return new OperationResult<PagedResult<AttachmentItemDto>>(PagedResult<AttachmentItemDto>.Empty());
        if ((request.TaskId.HasValue && request.TaskId.Value <= 0) || (request.UserId.HasValue && request.UserId.Value <= 0)) return new OperationResult<PagedResult<AttachmentItemDto>>(PagedResult<AttachmentItemDto>.Empty());
        var q = _unitOfWork.Attachments.Query.AsNoTracking();
        if (request.TaskId.HasValue) q = q.Where(x => x.TaskId == request.TaskId.Value);
        if (request.UserId.HasValue) q = q.Where(x => x.UserId == request.UserId.Value);
        if (!string.IsNullOrWhiteSpace(request.FileName)) q = q.Where(x => x.FileName.Contains(request.FileName));
        if (request.UploadedFrom.HasValue) q = q.Where(x => x.UploadedAt >= request.UploadedFrom.Value);
        if (request.UploadedTo.HasValue) q = q.Where(x => x.UploadedAt <= request.UploadedTo.Value);
        return new OperationResult<PagedResult<AttachmentItemDto>>(await q.OrderBy(x => x.Id).Select(x => new AttachmentItemDto { Id = x.Id, TaskId = x.TaskId, FileName = x.FileName, FilePath = x.FilePath, UploadedAt = x.UploadedAt, UserId = x.UserId }).GetPagedAsync(request.Page, request.PageSize, cancellationToken));
    }
}
