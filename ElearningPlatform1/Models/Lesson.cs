using System.ComponentModel.DataAnnotations;

namespace ElearningPlatform1.Models;

public class Lesson
{
    public int Id { get; set; }

    public int PartId { get; set; }
    public Part? Part { get; set; }

    [Required, MaxLength(200)]
    public string Titre { get; set; } = string.Empty;

    public string Contenu { get; set; } = string.Empty;

    public int Ordre { get; set; }

    public int DureeMinutes { get; set; }

    public ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();
    public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
}
