using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public interface IModeloMensagemAgendamento
{
    StatusAgendamento Status { get; }

    string Montar(DadosMensagemAgendamento dados);
}
