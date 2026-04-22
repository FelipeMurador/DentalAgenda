using DentalAgenda.Data;
using DentalAgenda.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DentalAgenda.Controllers;

public class AgendamentosController : Controller
{
    private readonly DentalAgendaDbContext _db;

    public AgendamentosController(DentalAgendaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(DateTime? dia)
    {
        var refDia = dia?.Date ?? DateTime.Today;
        var inicio = refDia;
        var fim = refDia.AddDays(1);

        var lista = await _db.Agendamentos
            .AsNoTracking()
            .Include(a => a.Paciente)
            .Include(a => a.Dentista)
            .Where(a => a.Inicio >= inicio && a.Inicio < fim)
            .OrderBy(a => a.Inicio)
            .ToListAsync();

        ViewBag.DiaReferencia = refDia;
        return View(lista);
    }

    public async Task<IActionResult> Create()
    {
        await PopularSelectsAsync();
        return View(new Agendamento
        {
            Inicio = ProximoSlot(DateTime.Now),
            Fim = ProximoSlot(DateTime.Now).AddMinutes(30),
            Status = StatusConsulta.Agendada
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Agendamento agendamento)
    {
        if (agendamento.Fim <= agendamento.Inicio)
            ModelState.AddModelError(nameof(agendamento.Fim), "O horário de fim deve ser depois do início.");

        if (await ConflitoAsync(agendamento.DentistaId, agendamento.Inicio, agendamento.Fim, null))
            ModelState.AddModelError(string.Empty, "Já existe consulta neste horário para o dentista selecionado.");

        if (!ModelState.IsValid)
        {
            await PopularSelectsAsync(agendamento.PacienteId, agendamento.DentistaId);
            return View(agendamento);
        }

        _db.Agendamentos.Add(agendamento);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { dia = agendamento.Inicio.Date });
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var agendamento = await _db.Agendamentos.FindAsync(id);
        if (agendamento is null)
            return NotFound();

        await PopularSelectsAsync(agendamento.PacienteId, agendamento.DentistaId);
        return View(agendamento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Agendamento agendamento)
    {
        if (id != agendamento.Id)
            return NotFound();

        if (agendamento.Fim <= agendamento.Inicio)
            ModelState.AddModelError(nameof(agendamento.Fim), "O horário de fim deve ser depois do início.");

        if (await ConflitoAsync(agendamento.DentistaId, agendamento.Inicio, agendamento.Fim, agendamento.Id))
            ModelState.AddModelError(string.Empty, "Já existe consulta neste horário para o dentista selecionado.");

        if (!ModelState.IsValid)
        {
            await PopularSelectsAsync(agendamento.PacienteId, agendamento.DentistaId);
            return View(agendamento);
        }

        try
        {
            _db.Update(agendamento);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Agendamentos.AnyAsync(e => e.Id == agendamento.Id))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index), new { dia = agendamento.Inicio.Date });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var agendamento = await _db.Agendamentos
            .AsNoTracking()
            .Include(a => a.Paciente)
            .Include(a => a.Dentista)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (agendamento is null)
            return NotFound();

        return View(agendamento);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var agendamento = await _db.Agendamentos.FindAsync(id);
        if (agendamento is not null)
        {
            var dia = agendamento.Inicio.Date;
            _db.Agendamentos.Remove(agendamento);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { dia });
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopularSelectsAsync(int? pacienteSelecionado = null, int? dentistaSelecionado = null)
    {
        var pacientes = await _db.Pacientes.AsNoTracking().OrderBy(p => p.Nome).ToListAsync();
        ViewBag.PacienteId = new SelectList(pacientes, nameof(Paciente.Id), nameof(Paciente.Nome), pacienteSelecionado);

        var dentistas = await _db.Dentistas.AsNoTracking().Where(d => d.Ativo).OrderBy(d => d.Nome).ToListAsync();
        ViewBag.DentistaId = new SelectList(dentistas, nameof(Dentista.Id), nameof(Dentista.Nome), dentistaSelecionado);
    }

    private async Task<bool> ConflitoAsync(int dentistaId, DateTime inicio, DateTime fim, int? ignoreId)
    {
        return await _db.Agendamentos
            .AnyAsync(a =>
                a.DentistaId == dentistaId &&
                a.Status != StatusConsulta.Cancelada &&
                (ignoreId == null || a.Id != ignoreId) &&
                a.Inicio < fim &&
                a.Fim > inicio);
    }

    private static DateTime ProximoSlot(DateTime referencia)
    {
        var arredondado = new DateTime(referencia.Year, referencia.Month, referencia.Day, referencia.Hour, 0, 0);
        if (referencia.Minute > 0)
            arredondado = arredondado.AddHours(1);
        return arredondado;
    }
}
