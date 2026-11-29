using System.Text.Json.Serialization;

namespace EventTicketingService.Api.DTOs;

/// <summary>Результат обработки запроса сервером</summary>
/// <typeparam name="T">Тип данных</typeparam>
public record ApiResult<T>
{
    /// <summary>Успешность выполненного запроса</summary>
    public required bool IsSuccess { get; init; }

    /// <summary>Сообщение</summary>
    public required string Message { get; init; }

    /// <summary>Дата и время ответа</summary>
    public DateTime DateTime { get; } = DateTime.Now;

    /// <summary>Данные от сервера</summary>
    public T? Data { get; init; }

    /// <summary>Тип ошибки</summary>
    [JsonIgnore]
    public ErrorType ErrorType { get; init; } = ErrorType.None;
}

/// <summary>Тип ошибки</summary>
public enum ErrorType
{
    /// <summary>Отсутствует</summary>
    None = 0,

    /// <summary>Ошибка поиска</summary>
    NotFound = 1,

    /// <summary>Внутренняя ошибка</summary>
    InnerError = 2
}