using System.Text.Json.Serialization;

namespace EventTicketingService.Api.DTOs;

public record ApiResult<T> where T : class
{
    public required bool IsSuccess { get; init; }
    public required string Message { get; init; }
    public DateTime DateTime { get; } = DateTime.Now;

    public T? Data { get; init; }

    [JsonIgnore]
    public ErrorType ErrorType { get; init; } = ErrorType.None;
}

/// <summary>Тип ошибки</summary>
public enum ErrorType
{
    None = 0,
    NotFound = 1,
    InnerError = 2
}