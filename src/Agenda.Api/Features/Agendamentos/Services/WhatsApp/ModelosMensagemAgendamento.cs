using Agenda.Api.Models;

namespace Agenda.Api.Features.Agendamentos;

public sealed class ModeloMensagemAgendado : IModeloMensagemAgendamento
{
    public StatusAgendamento Status => StatusAgendamento.Agendado;

    public string Montar(DadosMensagemAgendamento dados) =>
        $"Olá, {dados.PrimeiroNome}! Seu atendimento de {dados.NomeServico} está " +
        $"confirmado para {dados.Data} às {dados.Hora}. Valor: {dados.PrecoFormatado}. Até lá!";
}

public sealed class ModeloMensagemConcluido : IModeloMensagemAgendamento
{
    public StatusAgendamento Status => StatusAgendamento.Concluido;

    public string Montar(DadosMensagemAgendamento dados) =>
        $"Olá, {dados.PrimeiroNome}! Obrigada pela visita. Seu atendimento de " +
        $"{dados.NomeServico} foi concluído. Valor: {dados.PrecoFormatado}. Até a próxima!";
}

public sealed class ModeloMensagemCancelado : IModeloMensagemAgendamento
{
    public StatusAgendamento Status => StatusAgendamento.Cancelado;

    public string Montar(DadosMensagemAgendamento dados) =>
        $"Olá, {dados.PrimeiroNome}! Seu atendimento de {dados.NomeServico} do dia " +
        $"{dados.Data} às {dados.Hora} foi cancelado. Se quiser, é só me chamar para remarcarmos.";
}

public sealed class ModeloMensagemFaltou : IModeloMensagemAgendamento
{
    public StatusAgendamento Status => StatusAgendamento.Faltou;

    public string Montar(DadosMensagemAgendamento dados) =>
        $"Olá, {dados.PrimeiroNome}! Sentimos sua falta no atendimento de " +
        $"{dados.NomeServico} do dia {dados.Data} às {dados.Hora}. Quer remarcar? É só me avisar.";
}
