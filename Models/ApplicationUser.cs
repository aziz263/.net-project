using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace DabManager.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Le nom complet est obligatoire")]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Nom complet")]
    public string NomComplet { get; set; } = string.Empty;

    [Display(Name = "Date inscription")]
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
}
