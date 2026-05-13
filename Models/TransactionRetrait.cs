using System.ComponentModel.DataAnnotations;

namespace DabManager.Models;

public class TransactionRetrait : Transaction
{
    [Display(Name = "Avec agence")]
    public bool AvecAgence { get; set; }
}
