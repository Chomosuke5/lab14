using MediatR;
using Lab11_Zarate_Frodo.Application.Dtos;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;

namespace Lab11_Zarate_Frodo.Application.UseCases.Users.Queries;

public record GetUsersQuery : IRequest<List<UserDto>>;

public class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly IGenericRepository<User> _repository;

    public GetUsersQueryHandler(IGenericRepository<User> repository)
    {
        _repository = repository;
    }

    public async Task<List<UserDto>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        var users = await _repository.GetAllAsync();

        return users.Select(user => new UserDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        }).ToList();
    }
}