using EventTicketingService.Api.Models;

namespace EventTicketingService.Api.DTOs.Response;

/// <summary>Бронь</summary>
/// <param name="Id">Идентификатор</param>
/// <param name="EventId">Идентификатор события</param>
/// <param name="Status">Статус брони</param>
/// <param name="CreatedAt">Дата создания брони</param>
/// <param name="ProcessedAt">Дата обработки брони</param>
public sealed record BookingResponse(
    Guid Id,
    Guid EventId,
    BookingStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ProcessedAt);