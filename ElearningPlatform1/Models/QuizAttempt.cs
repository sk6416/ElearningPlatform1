using Microsoft.EntityFrameworkCore;

namespace ElearningPlatform1.Models;

public class QuizAttempt
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    public DateTime Debut { get; set; } = DateTime.UtcNow;
    public DateTime? Fin { get; set; }

    [Precision(5, 2)]
    public decimal Score { get; set; } = 0;

    public bool Reussi { get; set; } = false;

    public Certificate? Certificate { get; set; }
}
