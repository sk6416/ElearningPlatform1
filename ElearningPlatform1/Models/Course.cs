using System.ComponentModel.DataAnnotations;

namespace ElearningPlatform1.Models;

public class Course
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Titre { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(50)]
    public string? Niveau { get; set; }

    public bool Publie { get; set; } = false;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string FormateurId { get; set; } = string.Empty;
    public ApplicationUser? Formateur { get; set; }

    public int? CertificationId { get; set; }
    public Certification? Certification { get; set; }

    public ICollection<Part> Parts { get; set; } = new List<Part>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
