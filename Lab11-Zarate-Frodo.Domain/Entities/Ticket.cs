namespace Lab11_Zarate_Frodo.Domain.Entities;

public class Ticket
{
    public Guid TicketId { get; set; }

    public Guid UserId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = "abierto";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? ClosedAt { get; set; }

    public User User { get; set; } = null!;

    public ICollection<Response> Responses { get; set; }
        = new List<Response>();
}