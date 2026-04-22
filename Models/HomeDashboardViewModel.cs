namespace DentalAgenda.Models;

public class HomeDashboardViewModel
{
    public int ConsultasHoje { get; set; }
    public int PacientesCadastrados { get; set; }
    public int DentistasAtivos { get; set; }
    public IReadOnlyList<Agendamento> ProximasDoDia { get; set; } = Array.Empty<Agendamento>();
}
