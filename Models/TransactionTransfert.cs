using System.ComponentModel.DataAnnotations;

namespace DabManager.Models;

public class TransactionTransfert : Transaction
{
    [Required(ErrorMessage = "Le compte destinataire est obligatoire")]
    [StringLength(24, MinimumLength = 6)]
    [Display(Name = "Compte destinataire")]
    public string NumeroCompteDestinataire { get; set; } = string.Empty;
}
