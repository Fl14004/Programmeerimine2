namespace Projektijuhtimine.Application.Data.Repositories;
public class ProjectRepository : BaseRepository<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context) { }
}
