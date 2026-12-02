namespace Lab11_Zarate_Frodo.Domain.Entities;

public class User
{
    public Guid UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? Email { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Ticket> Tickets { get; set; }
        = new List<Ticket>();

    public ICollection<UserRole> UserRoles { get; set; }
        = new List<UserRole>();
}