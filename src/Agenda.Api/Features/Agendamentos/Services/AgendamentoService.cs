using Agenda.Api.Features.Clientes;
using Agenda.Api.Features.Expedientes;
using Agenda.Api.Features.Servicos;
using Agenda.Api.Exceptions;
using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public class AgendamentoService : IAgendamentoService
{
    private readonly IAgendamentoRepository _agendamentoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IServicoRepository _servicoRepository;
    private readonly IExpedienteRepository _expedienteRepository;

    public AgendamentoService(
        IAgendamentoRepository agendamentoRepository,
        IClienteRepository clienteRepository,
        IServicoRepository servicoRepository,
        IExpedienteRepository expedienteRepository)
    {
        _agendamentoRepository = agendamentoRepository;
        _clienteRepository = clienteRepository;
        _servicoRepository = servicoRepository;
        _expedienteRepository = expedienteRepository;
    }

    public async Task<AgendamentoResponse> CriarAsync(
        int profissionalId,
        CriarAgendamentoRequest request)
    {
        var cliente = await _clienteRepository.BuscarPorIdAsync(
                request.ClienteId!.Value, profissionalId)
            ?? throw new RecursoNaoEncontradoException("Cliente não encontrada.");

        var servico = await _servicoRepository.BuscarPorIdAsync(
                request.ServicoId!.Value, profissionalId)
            ?? throw new RecursoNaoEncontradoException("Serviço não encontrado.");

        var inicio = FusoDaAgenda.ParaHorarioLocal(request.Inicio!.Value);
        var fim = inicio.AddMinutes(servico.DuracaoMinutos);

        await GarantirDentroDoExpedienteAsync(profissionalId, inicio, fim);

        var agendamento = new Agendamento
        {
            ProfissionalId = profissionalId,
            ClienteId = cliente.Id,
            ServicoId = servico.Id,
            Inicio = inicio,
            Fim = fim,
            PrecoAplicado = servico.Preco,
            Status = StatusAgendamento.Agendado
        };

        var gravado = await _agendamentoRepository.TentarAdicionarSemConflitoAsync(agendamento);

        if (!gravado)
        {
            throw new ConflictException("Já existe um agendamento neste horário.");
        }

        return new AgendamentoDetalhe(
                agendamento.Id,
                cliente.Id,
                cliente.Nome,
                cliente.Telefone,
                servico.Id,
                servico.Nome,
                agendamento.Inicio,
                agendamento.Fim,
                agendamento.PrecoAplicado,
                agendamento.Status)
            .ParaResponse();
    }

    public async Task<IReadOnlyList<AgendamentoResponse>> ListarPorDataAsync(
        int profissionalId,
        DateOnly data)
    {
        var inicioDoDia = data.ToDateTime(TimeOnly.MinValue);
        var inicioDoProximoDia = inicioDoDia.AddDays(1);

        var agendamentos = await _agendamentoRepository.ListarPorPeriodoAsync(
            profissionalId,
            inicioDoDia,
            inicioDoProximoDia);

        return agendamentos.Select(agendamento => agendamento.ParaResponse()).ToList();
    }

    public async Task<AgendamentoResponse> AlterarStatusAsync(
        int profissionalId,
        int id,
        AlterarStatusRequest request)
    {
        var novoStatus = request.Status!.Value;

        var agendamento = await _agendamentoRepository.BuscarDetalhePorIdAsync(id, profissionalId)
            ?? throw new RecursoNaoEncontradoException("Agendamento não encontrado.");

        var motivoDaRecusa = TransicaoDeStatusAgendamento.ObterMotivoDaRecusa(
            agendamento.Status,
            novoStatus);

        if (motivoDaRecusa is not null)
        {
            throw new ConflictException(motivoDaRecusa);
        }

        var alterado = await _agendamentoRepository.TentarAlterarStatusAsync(
            id,
            profissionalId,
            agendamento.Status,
            novoStatus);

        if (!alterado)
        {
            throw new ConflictException(
                "O status do agendamento foi alterado por outra operação.");
        }

        return (agendamento with { Status = novoStatus }).ParaResponse();
    }

    private async Task GarantirDentroDoExpedienteAsync(
        int profissionalId,
        DateTime inicio,
        DateTime fim)
    {
        var expediente = await _expedienteRepository.BuscarPorDiaAsync(
                profissionalId, inicio.DayOfWeek)
            ?? throw new ValidacaoException("inicio", "A profissional não atende neste dia.");

        if (fim.Date != inicio.Date)
        {
            throw new ValidacaoException(
                "inicio",
                "O atendimento deve começar e terminar no mesmo dia.");
        }

        var horaInicio = TimeOnly.FromDateTime(inicio);
        var horaFim = TimeOnly.FromDateTime(fim);

        if (horaInicio < expediente.Inicio || horaFim > expediente.Fim)
        {
            throw new ValidacaoException(
                "inicio",
                "O atendimento deve ocorrer dentro do expediente do dia.");
        }
    }
}
