namespace Projektijuhtimine.Application.Data.Repositories;
public class ProjectMemberRepository : BaseRepository<ProjectMember>, IProjectMemberRepository
{
    public ProjectMemberRepository(ApplicationDbContext context) : base(context) { }
}
