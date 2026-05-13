namespace DabManager.ViewModels;

public class DashboardStatsViewModel
{
    public int NombreBanques { get; set; }
    public int NombreDabs { get; set; }
    public int NombreComptes { get; set; }
    public int NombreCartes { get; set; }
    public int NombreTransactions { get; set; }
    public decimal MontantTotalTransactions { get; set; }
    public decimal SoldeTotal { get; set; }
    public int NombreRetraits { get; set; }
    public int NombreTransferts { get; set; }
}
