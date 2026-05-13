using DabManager.Data;
using DabManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Controllers;

[Authorize(Roles = "Admin")]
public class CartesBancairesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartesBancairesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.CartesBancaires.Include(c => c.CompteBancaire).OrderBy(c => c.NumeroCarte).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await _context.CartesBancaires.Include(c => c.CompteBancaire).FirstOrDefaultAsync(c => c.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        await LoadComptesAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarteBancaire model)
    {
        if (!ModelState.IsValid)
        {
            await LoadComptesAsync();

            return View(model);
        }
        _context.CartesBancaires.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.CartesBancaires.FindAsync(id);
        if (model == null) return NotFound();
        await LoadComptesAsync();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CarteBancaire model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await LoadComptesAsync();

            return View(model);
        }
        _context.CartesBancaires.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.CartesBancaires.Include(c => c.CompteBancaire).FirstOrDefaultAsync(c => c.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.CartesBancaires.FindAsync(id);
        if (model != null)
        {
            _context.CartesBancaires.Remove(model);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadComptesAsync()
    {
        ViewBag.Comptes = new SelectList(await _context.ComptesBancaires.OrderBy(c => c.NumeroCompte).ToListAsync(), "Id", "NumeroCompte");
    }
}
