using Microsoft.AspNetCore.Identity;

namespace ElearningPlatform1.Models;

public class ApplicationUser : IdentityUser
{
    public string NomComplet { get; set; } = string.Empty;
    public int XPTotal { get; set; } = 0;
    public bool Actif { get; set; } = true;
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
}
