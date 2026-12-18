using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.Users;

public class DeleteUserCommand : IRequest<OperationResult>
{
    public int Id { get; set; }
}

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteUserCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult().AddPropertyError("Id", "Id peab olema positiivne.");
        var item = await _unitOfWork.Users.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (item is null) return new OperationResult().AddError("Kirjet ei leitud.");
        _unitOfWork.Users.Remove(item);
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
