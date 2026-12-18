using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.ProjectMembers;

public class DeleteProjectMemberCommand : IRequest<OperationResult>
{
    public int Id { get; set; }
}

public class DeleteProjectMemberCommandHandler : IRequestHandler<DeleteProjectMemberCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteProjectMemberCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult> Handle(DeleteProjectMemberCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0) return new OperationResult().AddPropertyError("Id", "Id peab olema positiivne.");
        var item = await _unitOfWork.ProjectMembers.Query.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (item is null) return new OperationResult().AddError("Kirjet ei leitud.");
        _unitOfWork.ProjectMembers.Remove(item);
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
