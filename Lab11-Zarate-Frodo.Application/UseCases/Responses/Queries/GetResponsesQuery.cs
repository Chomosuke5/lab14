using MediatR;
using Lab11_Zarate_Frodo.Application.Dtos;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;

namespace Lab11_Zarate_Frodo.Application.UseCases.Responses.Queries;

public record GetResponsesQuery : IRequest<List<ResponseDto>>;

public class GetResponsesQueryHandler
    : IRequestHandler<GetResponsesQuery, List<ResponseDto>>
{
    private readonly IGenericRepository<Response> _repository;

    public GetResponsesQueryHandler(
        IGenericRepository<Response> repository)
    {
        _repository = repository;
    }

    public async Task<List<ResponseDto>> Handle(
        GetResponsesQuery request,
        CancellationToken cancellationToken)
    {
        var responses = await _repository.GetAllAsync();

        return responses.Select(response => new ResponseDto
        {
            ResponseId = response.ResponseId,
            TicketId = response.TicketId,
            ResponderId = response.ResponderId,
            Message = response.Message,
            CreatedAt = response.CreatedAt
        }).ToList();
    }
}