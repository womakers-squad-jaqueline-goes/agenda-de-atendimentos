
namespace Agenda.Api.Features.Agendamentos;

public interface IMensagemWhatsAppService
{
    Task<MensagemWhatsAppResponse> ObterAsync(int profissionalId, int agendamentoId);
}
