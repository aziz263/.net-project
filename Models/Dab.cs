using System.ComponentModel.DataAnnotations;

namespace DabManager.Models;

public class Dab
{
    public int Id { get; set; }

    [Required(ErrorMessage = "L identifiant DAB est obligatoire")]
    [StringLength(30, MinimumLength = 3)]
    [Display(Name = "Code DAB")]
    public string DabId { get; set; } = string.Empty;

    [Required(ErrorMessage = "La localisation est obligatoire")]
    [StringLength(160)]
    public string Localisation { get; set; } = string.Empty;

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
