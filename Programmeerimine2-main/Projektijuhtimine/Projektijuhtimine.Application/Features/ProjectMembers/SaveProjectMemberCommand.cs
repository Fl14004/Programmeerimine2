using MediatR;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Dto;
using Projektijuhtimine.Application.Infrastructure.Results;

namespace Projektijuhtimine.Application.Features.ProjectMembers;

public class SaveProjectMemberCommand : IRequest<OperationResult<ProjectMemberDto>>
{
    public ProjectMemberDto Dto { get; set; } = new();
}

public class SaveProjectMemberCommandHandler : IRequestHandler<SaveProjectMemberCommand, OperationResult<ProjectMemberDto>>
{
    private readonly ApplicationDbContext _db;
    public SaveProjectMemberCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<ProjectMemberDto>> Handle(SaveProjectMemberCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        if (dto is null) return new OperationResult<ProjectMemberDto>().AddError("Andmed puuduvad.");
        if (!await _db.Projects.AnyAsync(x => x.Id == dto.ProjectId, cancellationToken)) return new OperationResult<ProjectMemberDto>().AddPropertyError("ProjectId", "Valitud projekti ei leitud.");
        if (!await _db.Users.AnyAsync(x => x.Id == dto.UserId, cancellationToken)) return new OperationResult<ProjectMemberDto>().AddPropertyError("UserId", "Valitud kasutajat ei leitud.");
        ProjectMember? item;
        if (dto.Id > 0)
        {
            item = await _db.Set<ProjectMember>().FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
            if (item is null) return new OperationResult<ProjectMemberDto>().AddError("Kirjet ei leitud.");
        }
        else
        {
            item = new ProjectMember();
            _db.Set<ProjectMember>().Add(item);
        }
                item.ProjectId = dto.ProjectId;
        item.UserId = dto.UserId;
        await _db.SaveChangesAsync(cancellationToken);
        dto.Id = item.Id;
        return new OperationResult<ProjectMemberDto>(dto);
    }
}
