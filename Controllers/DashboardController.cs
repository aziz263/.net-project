using DabManager.Data;
using DabManager.Models;
using DabManager.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var stats = new DashboardStatsViewModel
        {
            NombreBanques = await _context.Banques.CountAsync(),
            NombreDabs = await _context.Dabs.CountAsync(),
            NombreComptes = await _context.ComptesBancaires.CountAsync(),
            NombreCartes = await _context.CartesBancaires.CountAsync(),
            NombreTransactions = await _context.Transactions.CountAsync(),
            MontantTotalTransactions = await _context.Transactions.SumAsync(t => (decimal?)t.Montant) ?? 0,
            SoldeTotal = await _context.ComptesBancaires.SumAsync(c => (decimal?)c.Solde) ?? 0,
            NombreRetraits = await _context.Transactions.OfType<TransactionRetrait>().CountAsync(),
            NombreTransferts = await _context.Transactions.OfType<TransactionTransfert>().CountAsync()
        };

        return View(stats);
    }
}
