using Agenda.Api.Exceptions;
using Agenda.Api.Models;

namespace Agenda.Api.Features.Clientes;

public class ClienteService : IClienteService
{
    private const string MensagemClienteComAgendamentos =
        "Não é possível excluir a cliente porque há agendamentos vinculados.";

    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ClienteResponse>> ListarAsync(int profissionalId)
    {
        var clientes = await _repository.ListarAsync(profissionalId);

        return clientes.Select(ParaResponse).ToList();
    }

    public async Task<ClienteResponse> CriarAsync(int profissionalId, ClienteRequest request)
    {
        var cliente = new Cliente
        {
            Nome = request.Nome.Trim(),
            Telefone = request.Telefone,
            ProfissionalId = profissionalId
        };

        await _repository.AdicionarAsync(cliente);

        return ParaResponse(cliente);
    }

    public async Task<ClienteResponse> AtualizarAsync(
        int profissionalId,
        int id,
        ClienteRequest request)
    {
        var cliente = await BuscarOuFalharAsync(id, profissionalId);

        cliente.Nome = request.Nome.Trim();
        cliente.Telefone = request.Telefone;

        await _repository.AtualizarAsync(cliente);

        return ParaResponse(cliente);
    }

    public async Task RemoverAsync(int profissionalId, int id)
    {
        var cliente = await BuscarOuFalharAsync(id, profissionalId);

        // A segunda condição cobre o vínculo criado entre a checagem e a exclusão,
        // detectado pela restrição do banco.
        if (await _repository.PossuiAgendamentosAsync(cliente.Id)
            || !await _repository.TentarRemoverAsync(cliente))
        {
            throw new ConflictException(MensagemClienteComAgendamentos);
        }
    }

    private async Task<Cliente> BuscarOuFalharAsync(int id, int profissionalId)
    {
        return await _repository.BuscarPorIdAsync(id, profissionalId)
            ?? throw new RecursoNaoEncontradoException("Cliente não encontrada.");
    }

    private static ClienteResponse ParaResponse(Cliente cliente) => new()
    {
        Id = cliente.Id,
        Nome = cliente.Nome,
        Telefone = cliente.Telefone
    };
}
