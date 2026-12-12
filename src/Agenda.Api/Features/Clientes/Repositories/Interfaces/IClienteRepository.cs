using Agenda.Api.Models;

namespace Agenda.Api.Features.Clientes;

public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> ListarAsync(int profissionalId);
    Task<Cliente?> BuscarPorIdAsync(int id, int profissionalId);
    Task<bool> PossuiAgendamentosAsync(int id);
    Task AdicionarAsync(Cliente cliente);
    Task AtualizarAsync(Cliente cliente);
    Task<bool> TentarRemoverAsync(Cliente cliente);
}
