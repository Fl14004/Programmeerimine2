using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.Authentication;
namespace Projektijuhtimine.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthenticationController(IMediator mediator) => _mediator=mediator;
    [AllowAnonymous]
    [HttpPost("authenticate")]
    public async Task<IActionResult> Authenticate([FromBody] AuthenticateCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.Password))
            return BadRequest("E-post ja parool on kohustuslikud.");
        var result = await _mediator.Send(command);
        return result.HasErrors ? Unauthorized(result) : Ok(result.Value);
    }
}
