using System.ComponentModel.DataAnnotations;

namespace ElearningPlatform1.Models;

public class ChatMessage
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    // "user" pour l'etudiant, "assistant" pour le chatbot
    [Required, MaxLength(20)]
    public string Role { get; set; } = "user";

    [Required]
    public string Contenu { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.UtcNow;
}
