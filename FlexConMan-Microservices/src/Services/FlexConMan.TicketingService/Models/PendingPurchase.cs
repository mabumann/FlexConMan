using System.ComponentModel.DataAnnotations;

namespace FlexConMan.TicketingService.Models;

public class PendingPurchase
{
    [Key]
    public Guid CorrelationId { get; set; }

    [Required]
    [MaxLength(450)]
    public string CustomerId { get; set; } = string.Empty;

    [Required]
    public int SessionId { get; set; }

    [Required]
    public int TicketCount { get; set; }

    [Required]
    [MaxLength(20)]
    public string ContingentType { get; set; } = "ONLINE";

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "PENDING";

    public string? Message { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}
