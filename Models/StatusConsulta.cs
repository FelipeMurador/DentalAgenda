using System.ComponentModel.DataAnnotations;

namespace DentalAgenda.Models;

public enum StatusConsulta
{
    [Display(Name = "Agendada")]
    Agendada = 0,

    [Display(Name = "Confirmada")]
    Confirmada = 1,

    [Display(Name = "Realizada")]
    Realizada = 2,

    [Display(Name = "Cancelada")]
    Cancelada = 3,

    [Display(Name = "Falta")]
    Falta = 4
}
