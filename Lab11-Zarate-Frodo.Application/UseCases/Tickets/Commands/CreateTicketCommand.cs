using MediatR;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;

namespace Lab11_Zarate_Frodo.Application.UseCases.Tickets.Commands;

public record CreateTicketCommand(
    Guid UserId,
    string Title,
    string? Description
) : IRequest<Guid>;

public class CreateTicketCommandHandler
    : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly IGenericRepository<Ticket> _repository;

    public CreateTicketCommandHandler(
        IGenericRepository<Ticket> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = new Ticket
        {
            TicketId = Guid.NewGuid(),
            UserId = request.UserId,
            Title = request.Title,
            Description = request.Description,
            Status = "abierto",
            CreatedAt = DateTime.Now
        };

        await _repository.AddAsync(ticket);

        return ticket.TicketId;
    }
}