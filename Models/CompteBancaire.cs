using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DabManager.Models;

public class CompteBancaire
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le numero de compte est obligatoire")]
    [StringLength(24, MinimumLength = 6)]
    [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Le numero doit contenir uniquement des lettres majuscules et des chiffres")]
    [Display(Name = "Numero compte")]
    public string NumeroCompte { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le proprietaire est obligatoire")]
    [StringLength(100, MinimumLength = 3)]
    public string Proprietaire { get; set; } = string.Empty;

    [Range(0, 100000000, ErrorMessage = "Le solde doit etre positif")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Solde { get; set; }

    [Required]
    public TypeCompte Type { get; set; }

    [Required]
    public int BanqueId { get; set; }
    public Banque? Banque { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<CarteBancaire> Cartes { get; set; } = new List<CarteBancaire>();
}
