using Microsoft.EntityFrameworkCore;

namespace ElearningPlatform1.Models;

[Index(nameof(UserId), nameof(CourseId), IsUnique = true)]
public class Enrollment
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public DateTime DateInscription { get; set; } = DateTime.UtcNow;

    [Precision(5, 2)]
    public decimal Progression { get; set; } = 0;
}
