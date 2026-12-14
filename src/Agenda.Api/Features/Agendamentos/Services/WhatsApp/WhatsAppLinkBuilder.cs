namespace Agenda.Api.Features.Agendamentos;

public class WhatsAppLinkBuilder : IWhatsAppLinkBuilder
{
    private const string UrlBase = "https://wa.me/";
    private const string CodigoDoBrasil = "55";
    private const int TamanhoMinimoInternacional = 12;
    private const int TamanhoMaximoInternacional = 15;

    public bool TentarMontar(string telefone, string mensagem, out string link)
    {
        link = string.Empty;

        if (!TentarNormalizarNumero(telefone, out var numero))
        {
            return false;
        }

        link = $"{UrlBase}{numero}?text={Uri.EscapeDataString(mensagem)}";

        return true;
    }

    private static bool TentarNormalizarNumero(string telefone, out string numero)
    {
        var digitos = new string(telefone.Where(char.IsDigit).ToArray()).TrimStart('0');

        // DDD + número sem código do país: assume Brasil.
        if (digitos.Length is 10 or 11)
        {
            digitos = CodigoDoBrasil + digitos;
        }

        numero = digitos;

        return digitos.Length is >= TamanhoMinimoInternacional and <= TamanhoMaximoInternacional;
    }
}
