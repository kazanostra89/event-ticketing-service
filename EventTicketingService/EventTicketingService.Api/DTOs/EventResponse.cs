using System.ComponentModel.DataAnnotations;

namespace EventTicketingService.Api.DTOs;

/// <summary>Событие</summary>
public record EventResponse : EventRequest
{
    /// <summary>Идентификатор</summary>
    public required Guid Id { get; init; }
}