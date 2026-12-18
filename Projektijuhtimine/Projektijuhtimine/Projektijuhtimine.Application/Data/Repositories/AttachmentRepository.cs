namespace Projektijuhtimine.Application.Data.Repositories;
public class AttachmentRepository : BaseRepository<Attachment>, IAttachmentRepository
{
    public AttachmentRepository(ApplicationDbContext context) : base(context) { }
}
