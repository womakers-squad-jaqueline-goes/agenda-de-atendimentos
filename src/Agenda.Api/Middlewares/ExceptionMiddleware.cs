using Agenda.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Middlewares;

public class ExceptionMiddleware
{
    private const string TipoDeConteudo = "application/problem+json";

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            var problema = CriarProblemaDeNegocio(exception, context.Request.Path.Value);

            if (problema is null)
            {
                _logger.LogError(
                    exception,
                    "Erro inesperado ao processar a requisição.");

                problema = CriarProblemaInterno(context.Request.Path.Value);
            }

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode =
                problema.Status ?? StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(
                problema,
                problema.GetType(),
                options: null,
                contentType: TipoDeConteudo,
                cancellationToken: context.RequestAborted);
        }
    }

    private static ProblemDetails? CriarProblemaDeNegocio(
        Exception exception,
        string? caminho) => exception switch
    {
        ValidacaoException validacao => new ValidationProblemDetails(
            new Dictionary<string, string[]>
            {
                [validacao.Campo] = [validacao.Message]
            })
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Um ou mais erros de validação ocorreram.",
            Instance = caminho
        },

        RecursoNaoEncontradoException => CriarProblema(
            StatusCodes.Status404NotFound,
            "Recurso não encontrado.",
            exception.Message,
            caminho),

        ConflictException or EmailJaCadastradoException => CriarProblema(
            StatusCodes.Status409Conflict,
            "Conflito ao processar a solicitação.",
            exception.Message,
            caminho),

        CredenciaisInvalidasException => CriarProblema(
            StatusCodes.Status401Unauthorized,
            "Credenciais inválidas.",
            exception.Message,
            caminho),

        _ => null
    };

    private static ProblemDetails CriarProblemaInterno(string? caminho) =>
        CriarProblema(
            StatusCodes.Status500InternalServerError,
            "Erro interno do servidor.",
            "Não foi possível concluir a solicitação.",
            caminho);

    private static ProblemDetails CriarProblema(
        int status,
        string titulo,
        string detalhe,
        string? caminho) => new()
    {
        Status = status,
        Title = titulo,
        Detail = detalhe,
        Instance = caminho
    };
}