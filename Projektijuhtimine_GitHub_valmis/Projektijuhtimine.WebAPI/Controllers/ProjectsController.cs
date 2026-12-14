using MediatR;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.Projects;
namespace Projektijuhtimine.WebAPI.Controllers;
public class ProjectsController : ApiControllerBase
{
    private readonly IMediator _mediator;
    public ProjectsController(IMediator mediator) => _mediator = mediator;
    [HttpGet("get/{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetProjectQuery { Id = id }));
    }
    [HttpGet("list")]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
        Result(await _mediator.Send(new ListProjectsQuery { Page = page, PageSize = pageSize }));
}
