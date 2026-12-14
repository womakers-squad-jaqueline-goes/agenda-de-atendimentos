
namespace Agenda.Api.Features.Agendamentos;

public static class AgendamentoMapeamento
{
    public static AgendamentoResponse ParaResponse(this AgendamentoDetalhe detalhe) => new()
    {
        Id = detalhe.Id,
        Cliente = new ReferenciaResponse { Id = detalhe.ClienteId, Nome = detalhe.ClienteNome },
        Servico = new ReferenciaResponse { Id = detalhe.ServicoId, Nome = detalhe.ServicoNome },
        Inicio = detalhe.Inicio,
        Fim = detalhe.Fim,
        PrecoAplicado = detalhe.PrecoAplicado,
        Status = detalhe.Status
    };
}
