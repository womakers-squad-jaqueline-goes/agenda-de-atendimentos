using Agenda.Api.Exceptions;
using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public class MensagemWhatsAppService : IMensagemWhatsAppService
{
    private readonly IAgendamentoRepository _agendamentoRepository;
    private readonly IWhatsAppLinkBuilder _linkBuilder;
    private readonly IReadOnlyDictionary<StatusAgendamento, IModeloMensagemAgendamento> _modelos;

    public MensagemWhatsAppService(
        IAgendamentoRepository agendamentoRepository,
        IWhatsAppLinkBuilder linkBuilder,
        IEnumerable<IModeloMensagemAgendamento> modelos)
    {
        _agendamentoRepository = agendamentoRepository;
        _linkBuilder = linkBuilder;
        _modelos = modelos.ToDictionary(modelo => modelo.Status);
    }

    public async Task<MensagemWhatsAppResponse> ObterAsync(int profissionalId, int agendamentoId)
    {
        var agendamento = await _agendamentoRepository
                .BuscarDetalhePorIdAsync(agendamentoId, profissionalId)
            ?? throw new RecursoNaoEncontradoException("Agendamento não encontrado.");

        if (!_modelos.TryGetValue(agendamento.Status, out var modelo))
        {
            throw new InvalidOperationException(
                $"Não há modelo de mensagem para o status {agendamento.Status}.");
        }

        var dados = new DadosMensagemAgendamento(
            agendamento.ClienteNome,
            agendamento.ServicoNome,
            agendamento.Inicio,
            agendamento.PrecoAplicado);

        var mensagem = modelo.Montar(dados);

        if (!_linkBuilder.TentarMontar(agendamento.ClienteTelefone, mensagem, out var link))
        {
            throw new ValidacaoException(
                "telefone",
                "O telefone da cliente não é válido para envio pelo WhatsApp.");
        }

        return new MensagemWhatsAppResponse
        {
            Mensagem = mensagem,
            Link = link
        };
    }
}
