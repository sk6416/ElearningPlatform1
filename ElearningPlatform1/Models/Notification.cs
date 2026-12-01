using System.ComponentModel.DataAnnotations;

namespace ElearningPlatform1.Models;

public class Notification
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required, MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    public bool Lue { get; set; } = false;

    public DateTime Date { get; set; } = DateTime.UtcNow;
}
