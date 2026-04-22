using System.ComponentModel.DataAnnotations;

namespace DentalAgenda.Models;

public class Dentista
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório.")]
    [StringLength(120)]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(80)]
    [Display(Name = "Especialidade")]
    public string? Especialidade { get; set; }

    [Display(Name = "Atende consultas")]
    public bool Ativo { get; set; } = true;

    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
}
