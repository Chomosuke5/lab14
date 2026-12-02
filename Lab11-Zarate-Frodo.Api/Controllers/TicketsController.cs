
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Lab11_Zarate_Frodo.Application.UseCases.Tickets.Commands;
using Lab11_Zarate_Frodo.Application.UseCases.Tickets.Queries;

namespace Lab11_Zarate_Frodo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/Tickets
    [HttpGet]
    public async Task<IActionResult> GetTickets()
    {
        var tickets = await _mediator.Send(new GetTicketsQuery());
        return Ok(tickets);
    }

    // GET: api/Tickets/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTicketById(Guid id)
    {
        var ticket = await _mediator.Send(
            new GetTicketByIdQuery(id));

        if (ticket == null)
            return NotFound(new { Message = "Ticket no encontrado" });

        return Ok(ticket);
    }

    // POST: api/Tickets
    [HttpPost]
    public async Task<IActionResult> CreateTicket(
        [FromBody] CreateTicketCommand command)
    {
        var ticketId = await _mediator.Send(command);

        return Ok(new
        {
            Message = "Ticket creado correctamente",
            TicketId = ticketId
        });
    }

    // PUT: api/Tickets/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTicket(
        Guid id,
        [FromBody] UpdateTicketRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("El título es obligatorio.");

        if (request.Status is not ("abierto" or "en_proceso" or "cerrado"))
            return BadRequest("Estado no válido.");

        var command = new UpdateTicketCommand(
            id,
            request.Title,
            request.Description,
            request.Status
        );

        var updated = await _mediator.Send(command);

        if (!updated)
            return NotFound(new { Message = "Ticket no encontrado" });

        return Ok(new { Message = "Ticket actualizado correctamente" });
    }

    // DELETE: api/Tickets/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTicket(Guid id)
    {
        var deleted = await _mediator.Send(
            new DeleteTicketCommand(id));

        if (!deleted)
            return NotFound(new { Message = "Ticket no encontrado" });

        return Ok(new { Message = "Ticket eliminado correctamente" });
    }
}

public record UpdateTicketRequest(
    string Title,
    string? Description,
    string Status
);
