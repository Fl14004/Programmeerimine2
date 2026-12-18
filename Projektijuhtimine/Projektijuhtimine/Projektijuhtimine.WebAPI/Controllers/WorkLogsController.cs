using MediatR;
using Projektijuhtimine.Application.Dto;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.WorkLogs;
namespace Projektijuhtimine.WebAPI.Controllers;
public class WorkLogsController : AdminApiControllerBase
{
    private readonly IMediator _mediator;
    public WorkLogsController(IMediator mediator) => _mediator = mediator;
    [HttpGet("get/{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetWorkLogQuery { Id = id }));
    }
    [HttpGet("list")]
    public async Task<IActionResult> List([FromQuery] ListWorkLogsQuery query) =>
        Result(await _mediator.Send(query));

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] WorkLogDto dto) =>
        Result(await _mediator.Send(new SaveWorkLogCommand { Dto = dto }));

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _mediator.Send(new DeleteWorkLogCommand { Id = id }));
}
