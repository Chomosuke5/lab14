using MediatR;
using Lab11_Zarate_Frodo.Application.Dtos;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;

namespace Lab11_Zarate_Frodo.Application.UseCases.Tickets.Queries;

public record GetTicketByIdQuery(Guid Id) : IRequest<TicketDto?>;

public class GetTicketByIdQueryHandler
    : IRequestHandler<GetTicketByIdQuery, TicketDto?>
{
    private readonly IGenericRepository<Ticket> _repository;

    public GetTicketByIdQueryHandler(
        IGenericRepository<Ticket> repository)
    {
        _repository = repository;
    }

    public async Task<TicketDto?> Handle(
        GetTicketByIdQuery request,
        CancellationToken cancellationToken)
    {
        var ticket = await _repository.GetByIdAsync(request.Id);

        if (ticket == null)
            return null;

        return new TicketDto
        {
            TicketId = ticket.TicketId,
            UserId = ticket.UserId,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            ClosedAt = ticket.ClosedAt
        };
    }
}