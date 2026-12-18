namespace Projektijuhtimine.Application.Data.Repositories;
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    public UnitOfWork(ApplicationDbContext context, IProjectRepository projects, ITaskRepository tasks,
        IUserRepository users, IWorkLogRepository workLogs, IAttachmentRepository attachments, IProjectMemberRepository projectMembers)
    { _context=context; Projects=projects; Tasks=tasks; Users=users; WorkLogs=workLogs; Attachments=attachments; ProjectMembers=projectMembers; }
    public IProjectRepository Projects { get; }
    public ITaskRepository Tasks { get; }
    public IUserRepository Users { get; }
    public IWorkLogRepository WorkLogs { get; }
    public IAttachmentRepository Attachments { get; }
    public IProjectMemberRepository ProjectMembers { get; }
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _context.SaveChangesAsync(cancellationToken);
}
