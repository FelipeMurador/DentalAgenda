using DentalAgenda.Models;
using Microsoft.EntityFrameworkCore;

namespace DentalAgenda.Data;

public class DentalAgendaDbContext : DbContext
{
    public DentalAgendaDbContext(DbContextOptions<DentalAgendaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Dentista> Dentistas => Set<Dentista>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Paciente>(e =>
        {
            e.HasIndex(p => p.Cpf).IsUnique().HasFilter("[Cpf] IS NOT NULL AND [Cpf] <> ''");
            e.Property(p => p.Nome).HasMaxLength(120);
        });

        modelBuilder.Entity<Dentista>(e =>
        {
            e.Property(d => d.Nome).HasMaxLength(120);
        });

        modelBuilder.Entity<Agendamento>(e =>
        {
            e.HasOne(a => a.Paciente)
                .WithMany(p => p.Agendamentos)
                .HasForeignKey(a => a.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(a => a.Dentista)
                .WithMany(d => d.Agendamentos)
                .HasForeignKey(a => a.DentistaId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(a => new { a.DentistaId, a.Inicio });
        });
    }
}
