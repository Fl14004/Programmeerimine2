using MediatR;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.WorkLogs;
namespace Projektijuhtimine.WebAPI.Controllers;
public class WorkLogsController : ApiControllerBase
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
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
        Result(await _mediator.Send(new ListWorkLogsQuery { Page = page, PageSize = pageSize }));
}
