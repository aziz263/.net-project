using DabManager.Models;

namespace DabManager.ViewModels;

public class TransactionSearchViewModel
{
    public string? Libelle { get; set; }
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string? TypeTransaction { get; set; }
    public IEnumerable<Transaction> Transactions { get; set; } = new List<Transaction>();
}
