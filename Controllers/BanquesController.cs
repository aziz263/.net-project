using DabManager.Data;
using DabManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Controllers;

[Authorize(Roles = "Admin")]
public class BanquesController : Controller
{
    private readonly ApplicationDbContext _context;

    public BanquesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Banques.OrderBy(b => b.Nom).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await _context.Banques.Include(b => b.Comptes).FirstOrDefaultAsync(b => b.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Banque model)
    {
        if (!ModelState.IsValid)
        {

            return View(model);
        }
        _context.Banques.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.Banques.FindAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Banque model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {

            return View(model);
        }
        _context.Banques.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.Banques.Include(b => b.Comptes).FirstOrDefaultAsync(b => b.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.Banques.FindAsync(id);
        if (model != null)
        {
            _context.Banques.Remove(model);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
