// Middleware responsável pelo tratamento global de exceções da aplicação.
// Realizar o mapeamento para respostas padronizadas da API.
// erros de cliente (4xx) e erros internos (5xx) para observabilidade e diagnóstico.
using Api.Contracts;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Api.Middlewares;

public sealed class MiddlewareExcecaoGlobal
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<MiddlewareExcecaoGlobal> _logger;

    public MiddlewareExcecaoGlobal(RequestDelegate next, ILogger<MiddlewareExcecaoGlobal> logger)
    {
        _proximo = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _proximo(context);
        }
        catch (Exception ex)
        {
            await TratarExcecaoAsync(context, ex);
        }
    }

    private async Task TratarExcecaoAsync(HttpContext context, Exception exception)
    {
        var identificadorRastreio = context.TraceIdentifier;

        // Converte exceção técnica em código/mensagem de contrato da API.
        var (codigoStatus, codigoErro, mensagem, detalhes) = MapException(exception);

        // Erros 5xx são registrados como erro; 4xx como warning para observabilidade.
        if (codigoStatus >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled error. TraceId: {TraceId}", identificadorRastreio);
        }
        else
        {
            _logger.LogWarning(exception, "Handled error. TraceId: {TraceId}", identificadorRastreio);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = codigoStatus;

        var payloadErro = new RespostaErroApi
        {
            Data = DateTime.Today,
            IdRastreio = identificadorRastreio,
            Status = codigoStatus,
            Codigo = codigoErro,
            Mensagem = mensagem,
            Detalhes = detalhes
        };

        await context.Response.WriteAsJsonAsync(payloadErro);
    }

    private static (int StatusCode, string ErrorCode, string Message, IReadOnlyCollection<DetalheErroValidacaoApi>? Details) MapException(Exception ex)
    {
        // Mapeamento central para manter respostas previsíveis para o cliente.
        return ex switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "validation_error",
                validationException.Errors.FirstOrDefault()?.ErrorMessage ?? "Falha de validacao.",
                validationException.Errors
                    .Select(x => new DetalheErroValidacaoApi { Campo = x.PropertyName, Erro = x.ErrorMessage })
                    .ToArray()),

            ArgumentException => (
                StatusCodes.Status400BadRequest,
                "invalid_argument",
                ex.Message,
                null),

            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "not_found",
                ex.Message,
                null),

            DbUpdateException => (
                StatusCodes.Status500InternalServerError,
                "database_error",
                "Ocorreu um erro de banco de dados ao processar a requisicao.",
                null),

            _ => (
                StatusCodes.Status500InternalServerError,
                "internal_server_error",
                "Ocorreu um erro inesperado.",
                null)
        };
    }
}
