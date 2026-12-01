using Microsoft.EntityFrameworkCore;

namespace ElearningPlatform1.Models;

[Index(nameof(CodeUnique), IsUnique = true)]
public class Certificate
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int CertificationId { get; set; }
    public Certification? Certification { get; set; }

    public int QuizAttemptId { get; set; }
    public QuizAttempt? QuizAttempt { get; set; }

    public Guid CodeUnique { get; set; } = Guid.NewGuid();

    public DateTime DateEmission { get; set; } = DateTime.UtcNow;

    public string? CheminPDF { get; set; }

    public bool Revoque { get; set; } = false;
}
