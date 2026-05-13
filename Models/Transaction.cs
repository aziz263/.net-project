using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DabManager.Models;

public abstract class Transaction
{
    public int Id { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime Date { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Le libelle est obligatoire")]
    [StringLength(120, MinimumLength = 3)]
    public string Libelle { get; set; } = string.Empty;

    [Range(1, 1000000, ErrorMessage = "Le montant doit etre superieur a zero")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Montant { get; set; }

    [Required]
    public int CompteBancaireId { get; set; }
    public CompteBancaire? CompteBancaire { get; set; }

    [Required]
    public int DabIdRef { get; set; }
    public Dab? Dab { get; set; }
}
