using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public static class AgendamentoQueryExtensions
{
    public static IQueryable<Agendamento> DaProfissional(
        this IQueryable<Agendamento> agendamentos,
        int profissionalId) =>
        agendamentos.Where(agendamento => agendamento.ProfissionalId == profissionalId);

    /// <summary>
    /// Agendamentos que ocupam o intervalo informado:
    /// novoInicio &lt; existenteFim &amp;&amp; novoFim &gt; existenteInicio.
    /// Cancelados não ocupam horário. Horários encostados não conflitam.
    /// </summary>
    public static IQueryable<Agendamento> QueOcupamIntervalo(
        this IQueryable<Agendamento> agendamentos,
        DateTime inicio,
        DateTime fim) =>
        agendamentos.Where(agendamento =>
            agendamento.Status != StatusAgendamento.Cancelado
            && inicio < agendamento.Fim
            && fim > agendamento.Inicio);
}
