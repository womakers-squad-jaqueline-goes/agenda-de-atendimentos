using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public interface IAgendamentoRepository
{
    /// <summary>
    /// Confere o conflito e grava na mesma transação.
    /// Retorna false, sem gravar, quando o intervalo já está ocupado.
    /// </summary>
    Task<bool> TentarAdicionarSemConflitoAsync(Agendamento agendamento);

    Task<AgendamentoDetalhe?> BuscarDetalhePorIdAsync(int id, int profissionalId);

    Task<IReadOnlyList<AgendamentoDetalhe>> ListarPorPeriodoAsync(
        int profissionalId,
        DateTime inicioInclusivo,
        DateTime fimExclusivo);

    /// <summary>
    /// Altera o status somente se o registro ainda estiver no status atual informado.
    /// Retorna false quando outra operação já o alterou.
    /// </summary>
    Task<bool> TentarAlterarStatusAsync(
        int id,
        int profissionalId,
        StatusAgendamento statusAtual,
        StatusAgendamento novoStatus);
}
