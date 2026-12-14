
namespace Agenda.Api.Features.Agendamentos;

public interface IAgendamentoService
{
    Task<AgendamentoResponse> CriarAsync(int profissionalId, CriarAgendamentoRequest request);

    Task<IReadOnlyList<AgendamentoResponse>> ListarPorDataAsync(int profissionalId, DateOnly data);

    Task<AgendamentoResponse> AlterarStatusAsync(
        int profissionalId,
        int id,
        AlterarStatusRequest request);
}
