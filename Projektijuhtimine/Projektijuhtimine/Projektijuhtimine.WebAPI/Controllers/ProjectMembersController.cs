using MediatR;
using Projektijuhtimine.Application.Dto;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.ProjectMembers;
namespace Projektijuhtimine.WebAPI.Controllers;
public class ProjectMembersController : AdminApiControllerBase
{
    private readonly IMediator _mediator;
    public ProjectMembersController(IMediator mediator) => _mediator = mediator;
    [HttpGet("get/{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetProjectMemberQuery { Id = id }));
    }
    [HttpGet("list")]
    public async Task<IActionResult> List([FromQuery] ListProjectMembersQuery query) =>
        Result(await _mediator.Send(query));

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] ProjectMemberDto dto) =>
        Result(await _mediator.Send(new SaveProjectMemberCommand { Dto = dto }));

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _mediator.Send(new DeleteProjectMemberCommand { Id = id }));
}
