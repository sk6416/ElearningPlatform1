using System.ComponentModel.DataAnnotations;

namespace ElearningPlatform1.Models;

public class Question
{
    public int Id { get; set; }

    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    [Required]
    public string Enonce { get; set; } = string.Empty;

    // Les options sont stockees au format JSON, par exemple ["A","B","C","D"]
    public string OptionsJson { get; set; } = "[]";

    [Required, MaxLength(500)]
    public string BonneReponse { get; set; } = string.Empty;

    public string? Explication { get; set; }
}
