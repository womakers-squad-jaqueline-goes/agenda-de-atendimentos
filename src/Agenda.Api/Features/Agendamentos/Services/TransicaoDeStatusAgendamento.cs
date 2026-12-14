using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public static class TransicaoDeStatusAgendamento
{
    /// <summary>
    /// Somente Agendado pode virar Concluido, Cancelado ou Faltou, uma única vez.
    /// Retorna o motivo da recusa, ou null quando a transição é permitida.
    /// </summary>
    public static string? ObterMotivoDaRecusa(StatusAgendamento atual, StatusAgendamento novo)
    {
        if (atual != StatusAgendamento.Agendado)
        {
            return $"O agendamento já está {atual} e não pode mais ser alterado.";
        }

        if (novo == StatusAgendamento.Agendado)
        {
            return "Não é possível voltar um agendamento para Agendado.";
        }

        return null;
    }
}
