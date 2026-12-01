using Microsoft.EntityFrameworkCore;

namespace ElearningPlatform1.Models;

[Index(nameof(UserId), nameof(PartId), IsUnique = true)]
public class PartProgress
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int PartId { get; set; }
    public Part? Part { get; set; }

    public StatutProgression Statut { get; set; } = StatutProgression.Verrouillee;

    public DateTime? DateDeblocage { get; set; }
}
