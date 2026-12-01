using Microsoft.EntityFrameworkCore;

namespace ElearningPlatform1.Models;

[Index(nameof(UserId), nameof(LessonId), IsUnique = true)]
public class LessonProgress
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    public bool Terminee { get; set; } = false;

    public DateTime? Date { get; set; }
}
