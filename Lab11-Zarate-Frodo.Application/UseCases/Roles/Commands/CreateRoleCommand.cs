using MediatR;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;
namespace Lab11_Zarate_Frodo.Application.UseCases.Roles.Commands;
public record CreateRoleCommand(string RoleName) : IRequest<Guid>;
public sealed class CreateRoleCommandHandler(IGenericRepository<Role> repository) : IRequestHandler<CreateRoleCommand,Guid>
{
    public async Task<Guid> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RoleName)) throw new ArgumentException("El nombre es obligatorio.");
        var role = new Role { RoleId=Guid.NewGuid(), RoleName=request.RoleName };
        await repository.AddAsync(role);
        return role.RoleId;
    }
}
