namespace Projektijuhtimine.Application.Data.Repositories;
public interface IUnitOfWork
{
    IProjectRepository Projects { get; }
    ITaskRepository Tasks { get; }
    IUserRepository Users { get; }
    IWorkLogRepository WorkLogs { get; }
    IAttachmentRepository Attachments { get; }
    IProjectMemberRepository ProjectMembers { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
