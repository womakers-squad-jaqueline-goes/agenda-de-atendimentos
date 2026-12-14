
namespace Agenda.Api.Features.Servicos;

public interface IServicoService
{
    Task<IReadOnlyList<ServicoResponse>> ListarAsync(int profissionalId);
    Task<ServicoResponse> CriarAsync(int profissionalId, ServicoRequest request);
    Task<ServicoResponse> AtualizarAsync(int profissionalId, int id, ServicoRequest request);
    Task RemoverAsync(int profissionalId, int id);
}
