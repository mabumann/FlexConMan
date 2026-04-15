using System.ComponentModel.DataAnnotations;

namespace FlexConMan.ConferenceService.Models;

public class Presentation
{
    [Key]
    public int PreId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Speaker { get; set; }

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
