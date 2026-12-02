using MediatR;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;

namespace Lab11_Zarate_Frodo.Application.UseCases.Tickets.Commands;

public record DeleteTicketCommand(Guid Id) : IRequest<bool>;

public class DeleteTicketCommandHandler
    : IRequestHandler<DeleteTicketCommand, bool>
{
    private readonly IGenericRepository<Ticket> _repository;

    public DeleteTicketCommandHandler(
        IGenericRepository<Ticket> repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteTicketCommand request,
        CancellationToken cancellationToken)
    {
        var ticket = await _repository.GetByIdAsync(request.Id);

        if (ticket == null)
            return false;

        await _repository.DeleteAsync(ticket);

        return true;
    }
}