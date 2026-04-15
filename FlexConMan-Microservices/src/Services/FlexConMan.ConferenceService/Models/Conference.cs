using System.ComponentModel.DataAnnotations;

namespace FlexConMan.ConferenceService.Models;

public class Conference
{
    [Key]
    public int ConferenceId { get; set; }

    [Required]
    public int CcId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime DateFrom { get; set; }

    [Required]
    public DateTime DateTo { get; set; }

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
