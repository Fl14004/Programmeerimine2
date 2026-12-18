using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Attachments;

public class DeleteAttachmentCommand : IRequest<OperationResult>
{
    public int Id { get; set; }
}

public class DeleteAttachmentCommandHandler : IRequestHandler<DeleteAttachmentCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteAttachmentCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult> Handle(DeleteAttachmentCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult().AddPropertyError("Id", "Id peab olema positiivne.");
        var item = await _unitOfWork.Attachments.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (item is null) return new OperationResult().AddError("Kirjet ei leitud.");
        _unitOfWork.Attachments.Remove(item);
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
        catch (DbUpdateException)
        {
            return new OperationResult().AddError("Kirjet ei saa kustutada, sest seda kasutatakse teistes kirjetes.");
        }
    }
}
