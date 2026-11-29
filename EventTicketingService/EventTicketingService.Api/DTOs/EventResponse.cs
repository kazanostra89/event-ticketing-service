namespace EventTicketingService.Api.DTOs;

/// <summary>Событие ответа</summary>
public record EventResponse
{
    /// <summary>Идентификатор</summary>
    public required Guid Id { get; init; }

    /// <summary>Наименование</summary>
    public required string Title { get; init; }

    /// <summary>Описание</summary>
    public string? Description { get; init; }

    /// <summary>Дата начала</summary>
    public required DateTime StartAt { get; init; }

    /// <summary>Дата окончания</summary>
    public required DateTime EndAt { get; init; }
}