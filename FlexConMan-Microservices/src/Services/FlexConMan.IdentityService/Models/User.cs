using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FlexConMan.IdentityService.Models;

public class User : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Firstname { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
