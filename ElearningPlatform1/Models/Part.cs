using System.ComponentModel.DataAnnotations;

namespace ElearningPlatform1.Models;

public class Part
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Required, MaxLength(200)]
    public string Titre { get; set; } = string.Empty;

    public int Ordre { get; set; }

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public Quiz? Quiz { get; set; }
    public ICollection<PartProgress> PartProgresses { get; set; } = new List<PartProgress>();
}
