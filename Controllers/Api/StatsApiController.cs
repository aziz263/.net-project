using DabManager.Data;
using DabManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Controllers.Api;

[ApiController]
[Route("api/stats")]
[Authorize(Roles = "Admin")]
public class StatsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StatsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(new
        {
            banques = await _context.Banques.CountAsync(),
            dabs = await _context.Dabs.CountAsync(),
            comptes = await _context.ComptesBancaires.CountAsync(),
            cartes = await _context.CartesBancaires.CountAsync(),
            transactions = await _context.Transactions.CountAsync(),
            retraits = await _context.Transactions.OfType<TransactionRetrait>().CountAsync(),
            transferts = await _context.Transactions.OfType<TransactionTransfert>().CountAsync(),
            montantTotal = await _context.Transactions.SumAsync(t => (decimal?)t.Montant) ?? 0
        });
    }
}
