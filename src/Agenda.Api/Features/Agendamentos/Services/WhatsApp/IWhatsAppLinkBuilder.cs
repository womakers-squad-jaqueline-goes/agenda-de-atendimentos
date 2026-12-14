namespace Agenda.Api.Features.Agendamentos;

public interface IWhatsAppLinkBuilder
{
    /// <summary>Retorna false quando o telefone não permite montar um link válido.</summary>
    bool TentarMontar(string telefone, string mensagem, out string link);
}
