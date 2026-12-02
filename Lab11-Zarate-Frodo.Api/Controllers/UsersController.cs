using MediatR;
using Microsoft.AspNetCore.Mvc;
using Lab11_Zarate_Frodo.Application.UseCases.Users.Commands;
using Lab11_Zarate_Frodo.Application.UseCases.Users.Queries;
namespace Lab11_Zarate_Frodo.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UsersController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await mediator.Send(new GetUsersQuery()));
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        => Ok(new { UserId = await mediator.Send(command) });
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => await mediator.Send(new DeleteUserCommand(id)) ? NoContent() : NotFound();
}
