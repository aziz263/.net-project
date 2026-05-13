using System.ComponentModel.DataAnnotations;

namespace DabManager.Models;

public class CarteBancaire
{
    public int Id { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 6)]
    [Display(Name = "Numero carte")]
    public string NumeroCarte { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date expiration")]
    public DateTime DateExpiration { get; set; }

    public bool Active { get; set; } = true;

    [Required]
    public int CompteBancaireId { get; set; }
    public CompteBancaire? CompteBancaire { get; set; }
}
