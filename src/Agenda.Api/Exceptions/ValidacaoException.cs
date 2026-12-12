namespace Agenda.Api.Exceptions;

public class ValidacaoException : Exception
{
    public string Campo { get; }

    public ValidacaoException(string campo, string mensagem)
        : base(mensagem)
    {
        Campo = campo;
    }
}