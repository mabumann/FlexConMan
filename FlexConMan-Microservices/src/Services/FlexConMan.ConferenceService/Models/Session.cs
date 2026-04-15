using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlexConMan.ConferenceService.Models;

public class Session
{
    [Key]
    public int SessionId { get; set; }

    [Required]
    public DateTime Datetime { get; set; }

    [Required]
    public int RoomId { get; set; }

    [Required]
    public int ConferenceId { get; set; }

    [Required]
    public int PreId { get; set; }

    public int? ContingentId { get; set; }

    [ForeignKey(nameof(ConferenceId))]
    public Conference? Conference { get; set; }

    [ForeignKey(nameof(PreId))]
    public Presentation? Presentation { get; set; }

    [ForeignKey(nameof(ContingentId))]
    public Contingent? Contingent { get; set; }
}
