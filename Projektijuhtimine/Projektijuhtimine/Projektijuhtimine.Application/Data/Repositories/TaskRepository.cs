namespace Projektijuhtimine.Application.Data.Repositories;
public class TaskRepository : BaseRepository<ProjectTask>, ITaskRepository
{
    public TaskRepository(ApplicationDbContext context) : base(context) { }
}
