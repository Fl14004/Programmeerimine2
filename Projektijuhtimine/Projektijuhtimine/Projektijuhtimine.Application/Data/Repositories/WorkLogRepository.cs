namespace Projektijuhtimine.Application.Data.Repositories;
public class WorkLogRepository : BaseRepository<WorkLog>, IWorkLogRepository
{
    public WorkLogRepository(ApplicationDbContext context) : base(context) { }
}
