using DabManager.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Controllers.Api;

[ApiController]
[Route("api/transactions")]
[Authorize]
public class TransactionsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TransactionsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get(string? libelle, DateTime? dateDebut, DateTime? dateFin)
    {
        var query = _context.Transactions
            .Include(t => t.CompteBancaire)
            .Include(t => t.Dab)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(libelle)) query = query.Where(t => t.Libelle.Contains(libelle));
        if (dateDebut.HasValue) query = query.Where(t => t.Date >= dateDebut.Value);
        if (dateFin.HasValue) query = query.Where(t => t.Date <= dateFin.Value);

        var data = await query.OrderByDescending(t => t.Date)
            .Select(t => new
            {
                t.Id,
                t.Date,
                t.Libelle,
                t.Montant,
                Compte = t.CompteBancaire!.NumeroCompte,
                Dab = t.Dab!.DabId
            }).ToListAsync();

        return Ok(data);
    }
}
