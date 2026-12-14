namespace Agenda.Api.Exceptions;

public class RecursoNaoEncontradoException : Exception
{
    public RecursoNaoEncontradoException(string mensagem): base(mensagem) {}
}