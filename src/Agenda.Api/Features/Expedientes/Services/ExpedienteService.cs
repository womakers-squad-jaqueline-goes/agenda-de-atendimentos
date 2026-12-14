using Agenda.Api.Exceptions;
using Agenda.Api.Models;

namespace Agenda.Api.Features.Expedientes;

public class ExpedienteService : IExpedienteService
{
    private readonly IExpedienteRepository _repository;

    public ExpedienteService(IExpedienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ExpedienteResponse>> ListarAsync(int profissionalId)
    {
        var expedientes = await _repository.ListarAsync(profissionalId);

        return expedientes.Select(ParaResponse).ToList();
    }

    public async Task<ExpedienteResponse> DefinirAsync(
        int profissionalId,
        int dia,
        ExpedienteRequest request)
    {
        var diaDaSemana = ConverterDia(dia);
        var inicio = request.Inicio!.Value;
        var fim = request.Fim!.Value;

        if (inicio >= fim)
        {
            throw new ValidacaoException(
                "inicio",
                "O horário inicial deve ser menor que o horário final.");
        }

        var expediente = await _repository.BuscarPorDiaAsync(profissionalId, diaDaSemana);

        if (expediente is null)
        {
            expediente = new Expediente
            {
                ProfissionalId = profissionalId,
                DiaDaSemana = diaDaSemana,
                Inicio = inicio,
                Fim = fim
            };

            if (!await _repository.TentarAdicionarAsync(expediente))
            {
                throw new ConflictException("Já existe expediente definido para este dia.");
            }
        }
        else
        {
            expediente.Inicio = inicio;
            expediente.Fim = fim;

            await _repository.AtualizarAsync(expediente);
        }

        return ParaResponse(expediente);
    }

    public async Task RemoverAsync(int profissionalId, int dia)
    {
        var diaDaSemana = ConverterDia(dia);

        var expediente = await _repository.BuscarPorDiaAsync(profissionalId, diaDaSemana)
            ?? throw new RecursoNaoEncontradoException(
                "Não há expediente definido para este dia.");

        await _repository.RemoverAsync(expediente);
    }

    private static DayOfWeek ConverterDia(int dia)
    {
        if (dia is < 0 or > 6)
        {
            throw new ValidacaoException(
                "dia",
                "O dia deve estar entre 0 (domingo) e 6 (sábado).");
        }

        return (DayOfWeek)dia;
    }

    private static ExpedienteResponse ParaResponse(Expediente expediente) => new()
    {
        Dia = (int)expediente.DiaDaSemana,
        Inicio = expediente.Inicio,
        Fim = expediente.Fim
    };
}
