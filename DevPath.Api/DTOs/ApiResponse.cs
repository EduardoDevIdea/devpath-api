namespace DevPath.Api.DTOs;

/// <summary>
/// Envelope padrão para todas as respostas HTTP da API.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse<T> Ok(T? data, string message = "Operação realizada com sucesso.")
        => new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Created(T? data, string message = "Registro criado com sucesso.")
        => new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message, List<string>? errors = null)
        => new() { Success = false, Message = message, Data = default, Errors = errors };
}

public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T? data, string message = "Operação realizada com sucesso.")
        => ApiResponse<T>.Ok(data, message);

    public static ApiResponse<T> Created<T>(T? data, string message = "Registro criado com sucesso.")
        => ApiResponse<T>.Created(data, message);

    public static ApiResponse<object> Fail(string message, List<string>? errors = null)
        => new() { Success = false, Message = message, Data = null, Errors = errors };
}
