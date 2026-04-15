using System.ComponentModel.DataAnnotations;

namespace FlexConMan.TicketingService.Models;

public class Ticket
{
    [Key]
    public int OrderId { get; set; }

    [Required]
    [MaxLength(450)]
    public string CustomerId { get; set; } = string.Empty;

    [Required]
    public int SessionId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
