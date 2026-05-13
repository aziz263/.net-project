using DabManager.Data;
using DabManager.Models;
using DabManager.Patterns;
using DabManager.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ITransactionFactory _factory;

    public TransactionsController(ApplicationDbContext context, ITransactionFactory factory)
    {
        _context = context;
        _factory = factory;
    }

    public async Task<IActionResult> Index(string? libelle, DateTime? dateDebut, DateTime? dateFin, string? typeTransaction)
    {
        var query = _context.Transactions
            .Include(t => t.CompteBancaire)
            .Include(t => t.Dab)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(libelle))
        {
            query = query.Where(t => t.Libelle.Contains(libelle));
        }

        if (dateDebut.HasValue)
        {
            query = query.Where(t => t.Date >= dateDebut.Value);
        }

        if (dateFin.HasValue)
        {
            query = query.Where(t => t.Date <= dateFin.Value);
        }

        if (typeTransaction == "Retrait")
        {
            query = query.OfType<TransactionRetrait>();
        }
        else if (typeTransaction == "Transfert")
        {
            query = query.OfType<TransactionTransfert>();
        }

        var model = new TransactionSearchViewModel
        {
            Libelle = libelle,
            DateDebut = dateDebut,
            DateFin = dateFin,
            TypeTransaction = typeTransaction,
            Transactions = await query.OrderByDescending(t => t.Date).ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var transaction = await _context.Transactions
            .Include(t => t.CompteBancaire)
            .Include(t => t.Dab)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (transaction == null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    [HttpGet]
    public async Task<IActionResult> CreateRetrait()
    {
        await LoadSelectListsAsync();
        return View(new TransactionRetrait { Date = DateTime.Now });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRetrait(TransactionRetrait model)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync();
            return View(model);
        }

        var compte = await _context.ComptesBancaires.FindAsync(model.CompteBancaireId);
        if (compte == null)
        {
            ModelState.AddModelError(string.Empty, "Compte introuvable");
            await LoadSelectListsAsync();
            return View(model);
        }

        if (compte.Solde < model.Montant)
        {
            ModelState.AddModelError(string.Empty, "Solde insuffisant");
            await LoadSelectListsAsync();
            return View(model);
        }

        var transaction = _factory.CreateRetrait(model.Libelle, model.Montant, model.CompteBancaireId, model.DabIdRef, model.AvecAgence);
        compte.Solde -= model.Montant;
        _context.Transactions.Add(transaction);
        _context.AuditLogs.Add(new AuditLog
        {
            Action = "Creation retrait",
            Utilisateur = User.Identity?.Name,
            Details = $"Retrait de {model.Montant:N2} sur {compte.NumeroCompte}"
        });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> CreateTransfert()
    {
        await LoadSelectListsAsync();
        return View(new TransactionTransfert { Date = DateTime.Now });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTransfert(TransactionTransfert model)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync();
            return View(model);
        }

        var compteSource = await _context.ComptesBancaires.FindAsync(model.CompteBancaireId);
        if (compteSource == null)
        {
            ModelState.AddModelError(string.Empty, "Compte source introuvable");
            await LoadSelectListsAsync();
            return View(model);
        }

        if (compteSource.Solde < model.Montant)
        {
            ModelState.AddModelError(string.Empty, "Solde insuffisant");
            await LoadSelectListsAsync();
            return View(model);
        }

        var transaction = _factory.CreateTransfert(model.Libelle, model.Montant, model.CompteBancaireId, model.DabIdRef, model.NumeroCompteDestinataire);
        compteSource.Solde -= model.Montant;

        var compteDestinataire = await _context.ComptesBancaires.FirstOrDefaultAsync(c => c.NumeroCompte == model.NumeroCompteDestinataire);
        if (compteDestinataire != null)
        {
            compteDestinataire.Solde += model.Montant;
        }

        _context.Transactions.Add(transaction);
        _context.AuditLogs.Add(new AuditLog
        {
            Action = "Creation transfert",
            Utilisateur = User.Identity?.Name,
            Details = $"Transfert de {model.Montant:N2} vers {model.NumeroCompteDestinataire}"
        });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectListsAsync()
    {
        ViewBag.Comptes = new SelectList(await _context.ComptesBancaires.OrderBy(c => c.NumeroCompte).ToListAsync(), "Id", "NumeroCompte");
        ViewBag.Dabs = new SelectList(await _context.Dabs.OrderBy(d => d.DabId).ToListAsync(), "Id", "DabId");
    }
}
