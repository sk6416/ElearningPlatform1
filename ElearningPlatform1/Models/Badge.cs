using System.ComponentModel.DataAnnotations;

namespace ElearningPlatform1.Models;

public class Badge
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [MaxLength(200)]
    public string? Regle { get; set; }

    [MaxLength(100)]
    public string? Icone { get; set; }

    public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
}
