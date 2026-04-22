using System.Diagnostics;
using DentalAgenda.Data;
using DentalAgenda.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalAgenda.Controllers;

public class HomeController : Controller
{
    private readonly DentalAgendaDbContext _db;

    public HomeController(DentalAgendaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var hoje = DateTime.Today;
        var amanha = hoje.AddDays(1);

        var consultasHoje = await _db.Agendamentos.AsNoTracking()
            .CountAsync(a => a.Inicio >= hoje && a.Inicio < amanha && a.Status != StatusConsulta.Cancelada);

        var vm = new HomeDashboardViewModel
        {
            ConsultasHoje = consultasHoje,
            PacientesCadastrados = await _db.Pacientes.AsNoTracking().CountAsync(),
            DentistasAtivos = await _db.Dentistas.AsNoTracking().CountAsync(d => d.Ativo),
            ProximasDoDia = await _db.Agendamentos.AsNoTracking()
                .Include(a => a.Paciente)
                .Include(a => a.Dentista)
                .Where(a => a.Inicio >= hoje && a.Inicio < amanha && a.Status != StatusConsulta.Cancelada)
                .OrderBy(a => a.Inicio)
                .Take(12)
                .ToListAsync()
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
