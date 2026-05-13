using DabManager.Data;
using DabManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Controllers;

[Authorize(Roles = "Admin")]
public class DabsController : Controller
{
    private readonly ApplicationDbContext _context;

    public DabsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Dabs.OrderBy(d => d.DabId).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await _context.Dabs.Include(d => d.Transactions).FirstOrDefaultAsync(d => d.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Dab model)
    {
        if (!ModelState.IsValid)
        {

            return View(model);
        }
        _context.Dabs.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.Dabs.FindAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Dab model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {

            return View(model);
        }
        _context.Dabs.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.Dabs.Include(d => d.Transactions).FirstOrDefaultAsync(d => d.Id == id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.Dabs.FindAsync(id);
        if (model != null)
        {
            _context.Dabs.Remove(model);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
