using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ElearningPlatform1.Models;

public class Certification
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Partenaire { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Intitule { get; set; } = string.Empty;

    [Precision(5, 2)]
    public decimal NoteMinimale { get; set; } = 80;

    [MaxLength(300)]
    public string? LogoPath { get; set; }

    public Quiz? Quiz { get; set; }
    public ICollection<Course> Courses { get; set; } = new List<Course>();
    public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
}
