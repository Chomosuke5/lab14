using MediatR;
using Lab11_Zarate_Frodo.Application.Dtos;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;

namespace Lab11_Zarate_Frodo.Application.UseCases.Roles.Queries;

public record GetRolesQuery : IRequest<List<RoleDto>>;

public class GetRolesQueryHandler
    : IRequestHandler<GetRolesQuery, List<RoleDto>>
{
    private readonly IGenericRepository<Role> _repository;

    public GetRolesQueryHandler(IGenericRepository<Role> repository)
    {
        _repository = repository;
    }

    public async Task<List<RoleDto>> Handle(
        GetRolesQuery request,
        CancellationToken cancellationToken)
    {
        var roles = await _repository.GetAllAsync();

        return roles.Select(role => new RoleDto
        {
            RoleId = role.RoleId,
            RoleName = role.RoleName
        }).ToList();
    }
}