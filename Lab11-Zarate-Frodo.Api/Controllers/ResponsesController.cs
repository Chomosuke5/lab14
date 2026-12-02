using MediatR;
using Microsoft.AspNetCore.Mvc;
using Lab11_Zarate_Frodo.Application.UseCases.Responses.Commands;
using Lab11_Zarate_Frodo.Application.UseCases.Responses.Queries;
namespace Lab11_Zarate_Frodo.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ResponsesController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await mediator.Send(new GetResponsesQuery()));
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateResponseCommand command)
        => Ok(new { ResponseId = await mediator.Send(command) });
}
