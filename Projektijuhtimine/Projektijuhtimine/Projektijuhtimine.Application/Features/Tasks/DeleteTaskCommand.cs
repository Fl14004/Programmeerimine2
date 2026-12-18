using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Tasks;

public class DeleteTaskCommand : IRequest<OperationResult>
{
    public int Id { get; set; }
}

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteTaskCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult().AddPropertyError("Id", "Id peab olema positiivne.");
        var item = await _unitOfWork.Tasks.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (item is null) return new OperationResult().AddError("Kirjet ei leitud.");
        _unitOfWork.Tasks.Remove(item);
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
