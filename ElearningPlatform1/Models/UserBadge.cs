using Microsoft.EntityFrameworkCore;

namespace ElearningPlatform1.Models;

[PrimaryKey(nameof(UserId), nameof(BadgeId))]
public class UserBadge
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int BadgeId { get; set; }
    public Badge? Badge { get; set; }

    public DateTime DateObtention { get; set; } = DateTime.UtcNow;
}
