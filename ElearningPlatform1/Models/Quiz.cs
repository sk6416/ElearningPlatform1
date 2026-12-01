using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ElearningPlatform1.Models;

public class Quiz
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Titre { get; set; } = string.Empty;

    public TypeQuiz Type { get; set; } = TypeQuiz.Partie;

    [Precision(5, 2)]
    public decimal NoteMinimale { get; set; } = 80;

    public int? DureeMinutes { get; set; }

    public StatutQuiz Statut { get; set; } = StatutQuiz.Brouillon;

    public bool GenereParIA { get; set; } = false;

    public int? PartId { get; set; }
    public Part? Part { get; set; }

    public int? CertificationId { get; set; }
    public Certification? Certification { get; set; }

    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();
}
