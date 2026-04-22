using DentalAgenda.Data;
using DentalAgenda.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalAgenda.Controllers;

public class DentistasController : Controller
{
    private readonly DentalAgendaDbContext _db;

    public DentistasController(DentalAgendaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _db.Dentistas.AsNoTracking().OrderBy(d => d.Nome).ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Dentista dentista)
    {
        if (!ModelState.IsValid)
            return View(dentista);

        _db.Dentistas.Add(dentista);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var dentista = await _db.Dentistas.FindAsync(id);
        if (dentista is null)
            return NotFound();

        return View(dentista);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Dentista dentista)
    {
        if (id != dentista.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(dentista);

        try
        {
            _db.Update(dentista);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Dentistas.AnyAsync(e => e.Id == dentista.Id))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var dentista = await _db.Dentistas.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (dentista is null)
            return NotFound();

        return View(dentista);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var dentista = await _db.Dentistas.Include(d => d.Agendamentos).FirstOrDefaultAsync(d => d.Id == id);
        if (dentista is null)
            return RedirectToAction(nameof(Index));

        if (dentista.Agendamentos.Count > 0)
        {
            TempData["Erro"] = "Não é possível excluir dentista com consultas na base. Remova ou reassocie os agendamentos antes.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _db.Dentistas.Remove(dentista);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
