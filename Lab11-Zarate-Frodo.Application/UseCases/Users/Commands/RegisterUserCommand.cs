using System.Security.Cryptography;
using MediatR;
using Lab11_Zarate_Frodo.Domain.Entities;
using Lab11_Zarate_Frodo.Domain.Repositories;
namespace Lab11_Zarate_Frodo.Application.UseCases.Users.Commands;
public record RegisterUserCommand(string Username, string Password, string? Email) : IRequest<Guid>;
public sealed class RegisterUserCommandHandler(IGenericRepository<User> repository) : IRequestHandler<RegisterUserCommand,Guid>
{
    public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Usuario y contraseña son obligatorios.");
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(request.Password, salt, 210_000, HashAlgorithmName.SHA256, 32);
        var user = new User
        {
            UserId = Guid.NewGuid(), Username = request.Username, Email = request.Email,
            PasswordHash = $"pbkdf2-sha256:210000:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}",
            CreatedAt = DateTime.Now
        };
        await repository.AddAsync(user);
        return user.UserId;
    }
}
