using DabManager.Data;
using DabManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Controllers;

[Authorize(Roles = "Admin")]
public class ComptesBancairesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ComptesBancairesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.ComptesBancaires.Include(c => c.Banque).OrderBy(c => c.NumeroCompte).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await _context.ComptesBancaires.Include(c => c.Banque).Include(c => c.Cartes).Include(c => c.Transactions).FirstOrDefaultAsync(c => c.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        await LoadBanquesAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CompteBancaire model)
    {
        if (!ModelState.IsValid)
        {
            await LoadBanquesAsync();

            return View(model);
        }
        _context.ComptesBancaires.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.ComptesBancaires.FindAsync(id);
        if (model == null) return NotFound();
        await LoadBanquesAsync();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CompteBancaire model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await LoadBanquesAsync();

            return View(model);
        }
        _context.ComptesBancaires.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.ComptesBancaires.Include(c => c.Banque).Include(c => c.Cartes).Include(c => c.Transactions).FirstOrDefaultAsync(c => c.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.ComptesBancaires.FindAsync(id);
        if (model != null)
        {
            _context.ComptesBancaires.Remove(model);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadBanquesAsync()
    {
        ViewBag.Banques = new SelectList(await _context.Banques.OrderBy(b => b.Nom).ToListAsync(), "Id", "Nom");
    }
}
