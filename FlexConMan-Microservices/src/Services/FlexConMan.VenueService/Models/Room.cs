using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlexConMan.VenueService.Models;

public class Room
{
    [Key]
    public int RoomId { get; set; }

    [Required]
    public int CcId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int NumberOfSeats { get; set; }

    [ForeignKey(nameof(CcId))]
    public ConferenceCenter? ConferenceCenter { get; set; }
}
