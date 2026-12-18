using MediatR;
using Projektijuhtimine.Application.Dto;
using Microsoft.AspNetCore.Mvc;
using Projektijuhtimine.Application.Features.Users;
namespace Projektijuhtimine.WebAPI.Controllers;
public class UsersController : AdminApiControllerBase
{
    private readonly IMediator _mediator;
    public UsersController(IMediator mediator) => _mediator = mediator;
    [HttpGet("get/{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        if (id <= 0) return NotFound();
        return Result(await _mediator.Send(new GetUserQuery { Id = id }));
    }
    [HttpGet("list")]
    public async Task<IActionResult> List([FromQuery] ListUsersQuery query) =>
        Result(await _mediator.Send(query));

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] UserSaveDto dto) =>
        Result(await _mediator.Send(new SaveUserCommand
        {
            Dto = new UserDto { Id = dto.Id, Username = dto.Username, Email = dto.Email, IsAdmin = dto.IsAdmin },
            Password = dto.Password
        }));

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        Result(await _mediator.Send(new DeleteUserCommand { Id = id }));
}
