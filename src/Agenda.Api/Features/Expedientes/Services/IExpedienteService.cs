
namespace Agenda.Api.Features.Expedientes;

public interface IExpedienteService
{
    Task<IReadOnlyList<ExpedienteResponse>> ListarAsync(int profissionalId);
    Task<ExpedienteResponse> DefinirAsync(int profissionalId, int dia, ExpedienteRequest request);
    Task RemoverAsync(int profissionalId, int dia);
}
