using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public class AgendamentoResponse
{
    public int Id { get; set; }
    public ReferenciaResponse Cliente { get; set; } = new();
    public ReferenciaResponse Servico { get; set; } = new();
    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }
    public decimal PrecoAplicado { get; set; }
    public StatusAgendamento Status { get; set; }
}
