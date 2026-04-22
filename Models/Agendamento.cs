using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DentalAgenda.Models;

public class Agendamento
{
    public int Id { get; set; }

    [Display(Name = "Paciente")]
    public int PacienteId { get; set; }

    [Display(Name = "Dentista")]
    public int DentistaId { get; set; }

    [Required]
    [Display(Name = "Início")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime Inicio { get; set; }

    [Required]
    [Display(Name = "Fim")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime Fim { get; set; }

    [Display(Name = "Status")]
    public StatusConsulta Status { get; set; } = StatusConsulta.Agendada;

    [StringLength(120)]
    [Display(Name = "Procedimento / motivo")]
    public string? Procedimento { get; set; }

    [StringLength(500)]
    [Display(Name = "Observações")]
    public string? Observacoes { get; set; }

    [ForeignKey(nameof(PacienteId))]
    public Paciente Paciente { get; set; } = null!;

    [ForeignKey(nameof(DentistaId))]
    public Dentista Dentista { get; set; } = null!;
}
