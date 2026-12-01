using System.ComponentModel.DataAnnotations;

namespace ElearningPlatform1.Models;

public class XPTransaction
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int Points { get; set; }

    [MaxLength(200)]
    public string Motif { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.UtcNow;
}
