using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;
using Projektijuhtimine.Application.Validation;

namespace Projektijuhtimine.Application.Features.ProjectMembers;

public class SaveProjectMemberCommand : IRequest<OperationResult<ProjectMemberDto>>
{
    public ProjectMemberDto Dto { get; set; } = new();
}

public class SaveProjectMemberCommandHandler : IRequestHandler<SaveProjectMemberCommand, OperationResult<ProjectMemberDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public SaveProjectMemberCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<OperationResult<ProjectMemberDto>> Handle(SaveProjectMemberCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var validation = ProjectMemberDtoValidator.Validate(dto);
        if (validation.HasErrors) return validation;
        if (dto is null) return new OperationResult<ProjectMemberDto>().AddError("Andmed puuduvad.");
        if (!await _unitOfWork.Projects.Query.AnyAsync(x => x.Id == dto.ProjectId, cancellationToken)) return new OperationResult<ProjectMemberDto>().AddPropertyError("ProjectId", "Valitud projekti ei leitud.");
        if (!await _unitOfWork.Users.Query.AnyAsync(x => x.Id == dto.UserId, cancellationToken)) return new OperationResult<ProjectMemberDto>().AddPropertyError("UserId", "Valitud kasutajat ei leitud.");
        ProjectMember? item;
        if (dto.Id > 0)
        {
            item = await _unitOfWork.ProjectMembers.Query.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<ProjectMemberDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new ProjectMember();
            await _unitOfWork.ProjectMembers.AddAsync(item, cancellationToken);
        }
                item.ProjectId = dto.ProjectId;
        item.UserId = dto.UserId;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<ProjectMemberDto>(dto);
    }
}
