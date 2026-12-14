using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

/// <summary>Modelo de leitura: agendamento com os dados de cliente e serviço.</summary>
public sealed record AgendamentoDetalhe(
    int Id,
    int ClienteId,
    string ClienteNome,
    string ClienteTelefone,
    int ServicoId,
    string ServicoNome,
    DateTime Inicio,
    DateTime Fim,
    decimal PrecoAplicado,
    StatusAgendamento Status);
