using Agenda.Api.Exceptions;
using Agenda.Api.Models;

namespace Agenda.Api.Features.Servicos;

public class ServicoService : IServicoService
{
    private const string MensagemServicoComAgendamentos =
        "Não é possível excluir o serviço porque há agendamentos vinculados.";

    private readonly IServicoRepository _repository;

    public ServicoService(IServicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ServicoResponse>> ListarAsync(int profissionalId)
    {
        var servicos = await _repository.ListarAsync(profissionalId);

        return servicos.Select(ParaResponse).ToList();
    }

    public async Task<ServicoResponse> CriarAsync(int profissionalId, ServicoRequest request)
    {
        var servico = new Servico
        {
            ProfissionalId = profissionalId
        };

        Preencher(servico, request);

        await _repository.AdicionarAsync(servico);

        return ParaResponse(servico);
    }

    public async Task<ServicoResponse> AtualizarAsync(
        int profissionalId,
        int id,
        ServicoRequest request)
    {
        var servico = await BuscarOuFalharAsync(id, profissionalId);

        Preencher(servico, request);

        await _repository.AtualizarAsync(servico);

        return ParaResponse(servico);
    }

    public async Task RemoverAsync(int profissionalId, int id)
    {
        var servico = await BuscarOuFalharAsync(id, profissionalId);

        // A segunda condição cobre o vínculo criado entre a checagem e a exclusão,
        // detectado pela restrição do banco.
        if (await _repository.PossuiAgendamentosAsync(servico.Id)
            || !await _repository.TentarRemoverAsync(servico))
        {
            throw new ConflictException(MensagemServicoComAgendamentos);
        }
    }

    private async Task<Servico> BuscarOuFalharAsync(int id, int profissionalId)
    {
        return await _repository.BuscarPorIdAsync(id, profissionalId)
            ?? throw new RecursoNaoEncontradoException("Serviço não encontrado.");
    }

    private static void Preencher(Servico servico, ServicoRequest request)
    {
        servico.Nome = request.Nome.Trim();
        servico.DuracaoMinutos = request.DuracaoMinutos!.Value;
        servico.Preco = request.Preco!.Value;
    }

    private static ServicoResponse ParaResponse(Servico servico) => new()
    {
        Id = servico.Id,
        Nome = servico.Nome,
        DuracaoMinutos = servico.DuracaoMinutos,
        Preco = servico.Preco
    };
}
