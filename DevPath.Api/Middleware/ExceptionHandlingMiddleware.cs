using System.Text.Json;
using DevPath.Api.DTOs;

namespace DevPath.Api.Middleware;

/// <summary>
/// Converte exceções não tratadas em respostas JSON padronizadas.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (statusCode, message, errors) = ex switch
        {
            ArgumentException argumentEx => (
                StatusCodes.Status400BadRequest,
                string.IsNullOrWhiteSpace(argumentEx.Message) ? "Requisição inválida." : argumentEx.Message,
                new List<string> { argumentEx.Message }),
            UnauthorizedAccessException unauthorizedEx => (
                StatusCodes.Status401Unauthorized,
                string.IsNullOrWhiteSpace(unauthorizedEx.Message) ? "Não autorizado." : unauthorizedEx.Message,
                new List<string> { unauthorizedEx.Message }),
            KeyNotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                string.IsNullOrWhiteSpace(notFoundEx.Message) ? "Recurso não encontrado." : notFoundEx.Message,
                new List<string> { notFoundEx.Message }),
            InvalidOperationException conflictEx => (
                StatusCodes.Status409Conflict,
                string.IsNullOrWhiteSpace(conflictEx.Message) ? "Conflito ao processar a operação." : conflictEx.Message,
                new List<string> { conflictEx.Message }),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Erro interno do servidor.",
                null)
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(ex, "Exceção não tratada em {Method} {Path}", context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning(ex, "Exceção tratada ({StatusCode}) em {Method} {Path}", statusCode, context.Request.Method, context.Request.Path);
        }

        if (context.Response.HasStarted)
        {
            _logger.LogWarning("A resposta já foi iniciada; não é possível escrever o envelope de erro.");
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var payload = ApiResponse<object>.Fail(message, errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }
}
