namespace Agenda.Api.Features.Agendamentos;

public static class FusoDaAgenda
{
    private static readonly TimeZoneInfo SaoPaulo = ObterFuso();

    /// <summary>
    /// Converte para o horário de parede de São Paulo.
    /// Valores sem deslocamento (Unspecified) já são considerados horário local.
    /// </summary>
    public static DateTime ParaHorarioLocal(DateTime valor)
    {
        if (valor.Kind == DateTimeKind.Unspecified)
        {
            return valor;
        }

        var convertido = TimeZoneInfo.ConvertTime(valor, SaoPaulo);

        return DateTime.SpecifyKind(convertido, DateTimeKind.Unspecified);
    }

    private static TimeZoneInfo ObterFuso()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
        }
    }
}
