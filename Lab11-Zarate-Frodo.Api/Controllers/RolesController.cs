using MediatR;
using Microsoft.AspNetCore.Mvc;
using Lab11_Zarate_Frodo.Application.UseCases.Roles.Commands;
using Lab11_Zarate_Frodo.Application.UseCases.Roles.Queries;
namespace Lab11_Zarate_Frodo.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class RolesController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await mediator.Send(new GetRolesQuery()));
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand command)
        => Ok(new { RoleId = await mediator.Send(command) });
}
