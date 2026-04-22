using DentalAgenda.Data;
using DentalAgenda.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalAgenda.Controllers;

public class PacientesController : Controller
{
    private readonly DentalAgendaDbContext _db;

    public PacientesController(DentalAgendaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? busca)
    {
        var query = _db.Pacientes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var b = busca.Trim();
            query = query.Where(p =>
                p.Nome.Contains(b) ||
                (p.Telefone != null && p.Telefone.Contains(b)) ||
                (p.Email != null && p.Email.Contains(b)) ||
                (p.Cpf != null && p.Cpf.Contains(b)));
        }

        return View(await query.OrderBy(p => p.Nome).ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Paciente paciente)
    {
        if (!ModelState.IsValid)
            return View(paciente);

        _db.Pacientes.Add(paciente);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var paciente = await _db.Pacientes.FindAsync(id);
        if (paciente is null)
            return NotFound();

        return View(paciente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Paciente paciente)
    {
        if (id != paciente.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(paciente);

        try
        {
            _db.Update(paciente);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Pacientes.AnyAsync(e => e.Id == paciente.Id))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
            return NotFound();

        var paciente = await _db.Pacientes
            .AsNoTracking()
            .Include(p => p.Agendamentos)
            .ThenInclude(a => a.Dentista)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (paciente is null)
            return NotFound();

        return View(paciente);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var paciente = await _db.Pacientes.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (paciente is null)
            return NotFound();

        return View(paciente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _db.Pacientes.Include(p => p.Agendamentos).FirstOrDefaultAsync(p => p.Id == id);
        if (paciente is null)
            return RedirectToAction(nameof(Index));

        if (paciente.Agendamentos.Count > 0)
        {
            TempData["Erro"] = "Não é possível excluir paciente com consultas agendadas. Cancele ou remova os agendamentos primeiro.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _db.Pacientes.Remove(paciente);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
