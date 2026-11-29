namespace EventTicketingService.Api.DTOs;

/// <summary>Событие ответа</summary>
public record EventResponse : EventRequest
{
    /// <summary>Идентификатор</summary>
    public required Guid Id { get; init; }
}