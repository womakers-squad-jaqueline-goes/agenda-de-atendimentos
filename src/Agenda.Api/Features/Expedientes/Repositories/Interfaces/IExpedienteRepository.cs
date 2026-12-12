using Agenda.Api.Models;

namespace Agenda.Api.Features.Expedientes;

public interface IExpedienteRepository
{
    Task<IReadOnlyList<Expediente>> ListarAsync(int profissionalId);
    Task<Expediente?> BuscarPorDiaAsync(int profissionalId, DayOfWeek dia);
    Task<bool> TentarAdicionarAsync(Expediente expediente);
    Task AtualizarAsync(Expediente expediente);
    Task RemoverAsync(Expediente expediente);
}
