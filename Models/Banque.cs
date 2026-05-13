using System.ComponentModel.DataAnnotations;

namespace DabManager.Models;

public class Banque
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le code est obligatoire")]
    [Range(1, 999999, ErrorMessage = "Le code doit etre positif")]
    public int Code { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(120, MinimumLength = 2)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L email est obligatoire")]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La rue est obligatoire")]
    [StringLength(180)]
    public string Rue { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire")]
    [StringLength(80)]
    public string Ville { get; set; } = string.Empty;

    public ICollection<CompteBancaire> Comptes { get; set; } = new List<CompteBancaire>();
}
