using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
namespace Projektijuhtimine.Application.Features.Attachments;
public class GetAttachmentQueryHandler : IRequestHandler<GetAttachmentQuery, OperationResult<AttachmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetAttachmentQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
    public async Task<OperationResult<AttachmentDto>> Handle(GetAttachmentQuery request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult<AttachmentDto>().AddPropertyError("Id", "Id peab olema positiivne.");
        return new OperationResult<AttachmentDto>(await _unitOfWork.Attachments.Query.AsNoTracking().Where(x => x.Id == request.Id).Select(x => new AttachmentDto { Id = x.Id, TaskId = x.TaskId, FileName = x.FileName, FilePath = x.FilePath, UploadedAt = x.UploadedAt, UserId = x.UserId }).FirstOrDefaultAsync(cancellationToken));
    }
}
