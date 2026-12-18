using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projektijuhtimine.Application.Authentication;
using Projektijuhtimine.Application.Data;
using Projektijuhtimine.Application.Data.Repositories;
using Projektijuhtimine.Application.Files;
namespace Projektijuhtimine.WebAPI.Controllers;
[ApiController]
[Authorize]
[Route("api/public")]
public class PublicController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork; private readonly IUserProvider _user; private readonly IFileClient _files;
    public PublicController(IUnitOfWork unitOfWork, IUserProvider user, IFileClient files) { _unitOfWork=unitOfWork; _user=user; _files=files; }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var id = _user.GetUserId();
        if (!id.HasValue) return Unauthorized();
        var user = await _unitOfWork.Users.Query.AsNoTracking().Where(x => x.Id == id.Value)
            .Select(x => new { x.Id, x.Username, x.Email }).SingleOrDefaultAsync();
        return user == null ? NotFound() : Ok(user);
    }

    [HttpGet("my-tasks")]
    public async Task<IActionResult> MyTasks()
    {
        var id = _user.GetUserId();
        if (!id.HasValue) return Unauthorized();
        var tasks = await _unitOfWork.Tasks.Query.AsNoTracking().Where(x => x.ResponsibleUserId == id.Value)
            .Select(x => new { x.Id, x.Title, x.ProjectId, x.StartDate, x.IsCompleted }).ToListAsync();
        return Ok(tasks);
    }

    [HttpPost("my-tasks/{taskId:int}/complete")]
    public async Task<IActionResult> CompleteMyTask(int taskId)
    {
        var id = _user.GetUserId();
        if (!id.HasValue) return Unauthorized();
        var task = await _unitOfWork.Tasks.Query.SingleOrDefaultAsync(x => x.Id == taskId && x.ResponsibleUserId == id.Value);
        if (task == null) return NotFound();
        task.IsCompleted = true;
        await _unitOfWork.SaveChangesAsync();
        return Ok(new { task.Id, task.IsCompleted });
    }

    [HttpGet("my-tasks/{taskId:int}/files")]
    public async Task<IActionResult> ListMyTaskFiles(int taskId)
    {
        var id = _user.GetUserId();
        if (!id.HasValue) return Unauthorized();
        var ownsTask = await _unitOfWork.Tasks.Query.AnyAsync(x => x.Id == taskId && x.ResponsibleUserId == id.Value);
        if (!ownsTask) return NotFound();
        var files = await _unitOfWork.Attachments.Query.AsNoTracking().Where(x => x.TaskId == taskId && x.UserId == id.Value)
            .Select(x => new { x.Id, x.FileName, x.UploadedAt }).ToListAsync();
        return Ok(files);
    }

    [HttpPost("my-tasks/{taskId:int}/files")]
    [RequestSizeLimit(20_000_000)]
    public async Task<IActionResult> AddMyTaskFile(int taskId, IFormFile file)
    {
        var id = _user.GetUserId();
        if (!id.HasValue) return Unauthorized();
        if (file == null || file.Length == 0) return BadRequest("Fail puudub või on tühi.");
        if (file.Length > 20_000_000) return BadRequest("Fail on liiga suur.");
        var ownsTask = await _unitOfWork.Tasks.Query.AnyAsync(x => x.Id == taskId && x.ResponsibleUserId == id.Value);
        if (!ownsTask) return NotFound();
        var stored = await _files.SaveAsync(file.OpenReadStream(), file.FileName);
        var attachment = new Attachment { TaskId=taskId, UserId=id.Value, FileName=Path.GetFileName(file.FileName), FilePath=stored, UploadedAt=DateTime.UtcNow };
        await _unitOfWork.Attachments.AddAsync(attachment);
        await _unitOfWork.SaveChangesAsync();
        return Ok(new { attachment.Id, attachment.FileName });
    }

    [HttpGet("my-files/{id:int}")]
    public async Task<IActionResult> GetMyFile(int id)
    {
        var userId = _user.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        var file = await _unitOfWork.Attachments.Query.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId.Value);
        if (file == null) return NotFound();
        var stream = await _files.OpenReadAsync(file.FilePath);
        return stream == null ? NotFound() : File(stream, "application/octet-stream", file.FileName);
    }

    [HttpDelete("my-files/{id:int}")]
    public async Task<IActionResult> DeleteMyFile(int id)
    {
        var userId = _user.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        var file = await _unitOfWork.Attachments.Query.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId.Value);
        if (file == null) return NotFound();
        await _files.DeleteAsync(file.FilePath);
        _unitOfWork.Attachments.Remove(file);
        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }
}
