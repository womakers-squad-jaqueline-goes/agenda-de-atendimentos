using Agenda.Api.Models;

namespace Agenda.Api.Features.Servicos;

public interface IServicoRepository
{
    Task<IReadOnlyList<Servico>> ListarAsync(int profissionalId);
    Task<Servico?> BuscarPorIdAsync(int id, int profissionalId);
    Task<bool> PossuiAgendamentosAsync(int id);
    Task AdicionarAsync(Servico servico);
    Task AtualizarAsync(Servico servico);
    Task<bool> TentarRemoverAsync(Servico servico);
}
