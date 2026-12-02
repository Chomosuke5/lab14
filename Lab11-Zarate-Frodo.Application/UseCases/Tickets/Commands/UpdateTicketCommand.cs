using MediatR;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;

namespace Lab11_Zarate_Frodo.Application.UseCases.Tickets.Commands;

public record UpdateTicketCommand(
    Guid TicketId,
    string Title,
    string? Description,
    string Status
) : IRequest<bool>;

public class UpdateTicketCommandHandler
    : IRequestHandler<UpdateTicketCommand, bool>
{
    private readonly IGenericRepository<Ticket> _repository;

    public UpdateTicketCommandHandler(
        IGenericRepository<Ticket> repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        UpdateTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _repository.GetByIdAsync(request.TicketId);

        if (ticket == null)
            return false;

        if (request.Status != "abierto" &&
            request.Status != "en_proceso" &&
            request.Status != "cerrado")
        {
            throw new ArgumentException("Estado de ticket no válido.");
        }

        ticket.Title = request.Title;
        ticket.Description = request.Description;
        ticket.Status = request.Status;

        if (request.Status == "cerrado")
        {
            ticket.ClosedAt ??= DateTime.Now;
        }
        else
        {
            ticket.ClosedAt = null;
        }

        await _repository.UpdateAsync(ticket);

        return true;
    }
}