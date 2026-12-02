using MediatR;
using Lab11_Zarate_Frodo.Application.Dtos;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;

namespace Lab11_Zarate_Frodo.Application.UseCases.Tickets.Queries;

public record GetTicketsQuery : IRequest<List<TicketDto>>;

public class GetTicketsQueryHandler
    : IRequestHandler<GetTicketsQuery, List<TicketDto>>
{
    private readonly IGenericRepository<Ticket> _repository;

    public GetTicketsQueryHandler(
        IGenericRepository<Ticket> repository)
    {
        _repository = repository;
    }

    public async Task<List<TicketDto>> Handle(
        GetTicketsQuery request,
        CancellationToken cancellationToken)
    {
        var tickets = await _repository.GetAllAsync();

        return tickets.Select(ticket => new TicketDto
        {
            TicketId = ticket.TicketId,
            UserId = ticket.UserId,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            ClosedAt = ticket.ClosedAt
        }).ToList();
    }
}