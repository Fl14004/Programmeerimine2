using MediatR;
using Projektijuhtimine.Application.Dto;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.Tasks;
namespace Projektijuhtimine.WebAPI.Controllers;
public class TasksController : AdminApiControllerBase
{
    private readonly IMediator _mediator;
    public TasksController(IMediator mediator) => _mediator = mediator;
    [HttpGet("get/{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetTaskQuery { Id = id }));
    }
    [HttpGet("list")]
    public async Task<IActionResult> List([FromQuery] ListTasksQuery query) =>
        Result(await _mediator.Send(query));

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] TaskDto dto) =>
        Result(await _mediator.Send(new SaveTaskCommand { Dto = dto }));

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _mediator.Send(new DeleteTaskCommand { Id = id }));
}
