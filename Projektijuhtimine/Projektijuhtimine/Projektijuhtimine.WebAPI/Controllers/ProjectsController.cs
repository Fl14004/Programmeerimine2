using MediatR;
using Projektijuhtimine.Application.Dto;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.Projects;
namespace Projektijuhtimine.WebAPI.Controllers;
public class ProjectsController : AdminApiControllerBase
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
    public async Task<IActionResult> List([FromQuery] ListProjectsQuery query) =>
        Result(await _mediator.Send(query));

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] ProjectDto dto) =>
        Result(await _mediator.Send(new SaveProjectCommand { Dto = dto }));

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _mediator.Send(new DeleteProjectCommand { Id = id }));
}
