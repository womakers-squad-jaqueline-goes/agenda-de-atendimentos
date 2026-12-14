using System.Globalization;

namespace Agenda.Api.Features.Agendamentos;

public sealed record DadosMensagemAgendamento(
    string NomeCliente,
    string NomeServico,
    DateTime Inicio,
    decimal Preco)
{
    public string PrimeiroNome =>
        NomeCliente.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()
        ?? NomeCliente;

    public string Data => Inicio.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public string Hora => Inicio.ToString("HH:mm", CultureInfo.InvariantCulture);

    public string PrecoFormatado =>
        "R$ " + Preco.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');
}
