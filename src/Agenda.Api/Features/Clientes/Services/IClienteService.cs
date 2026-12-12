
namespace Agenda.Api.Features.Clientes;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteResponse>> ListarAsync(int profissionalId);
    Task<ClienteResponse> CriarAsync(int profissionalId, ClienteRequest request);
    Task<ClienteResponse> AtualizarAsync(int profissionalId, int id, ClienteRequest request);
    Task RemoverAsync(int profissionalId, int id);
}
