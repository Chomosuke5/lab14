using MediatR;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;
namespace Lab11_Zarate_Frodo.Application.UseCases.Users.Commands;
public record DeleteUserCommand(Guid UserId) : IRequest<bool>;
public sealed class DeleteUserCommandHandler(IGenericRepository<User> repository) : IRequestHandler<DeleteUserCommand,bool>
{
    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(request.UserId);
        if (user is null) return false;
        await repository.DeleteAsync(user);
        return true;
    }
}
