using EventTicketingService.Api.Exceptions;

namespace EventTicketingService.Api.Models;

/// <summary>Бронь</summary>
public sealed class Booking
{
    /// <summary>
    /// Инициализирует новый экземпляр брони
    /// </summary>
    /// <param name="eventId">Идентификатор события</param>
    /// <param name="processedAt">Дата и время обработки брони</param>
    public Booking(Guid eventId, DateTimeOffset? processedAt = null)
    {
        if (eventId == Guid.Empty)
            throw new DomainValidationException("Идентификатор события не может быть пустым!", nameof(EventId));

        if (processedAt != null && processedAt <= DateTimeOffset.UtcNow)
            throw new DomainValidationException("Дата обработки брони должна быть позже даты создания брони!", nameof(ProcessedAt));

        Id = Guid.NewGuid();
        EventId = eventId;
        CreatedAt = DateTimeOffset.UtcNow;
        Status = BookingStatus.Pending;
        ProcessedAt = processedAt?.ToUniversalTime();
    }

    /// <summary>Идентификатор</summary>
    public Guid Id { get; }

    /// <summary>Идентификатор события</summary>
    public Guid EventId { get; }

    /// <summary>Статус брони</summary>
    public BookingStatus Status { get; }

    /// <summary>Дата создания брони</summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>Дата обработки брони</summary>
    public DateTimeOffset? ProcessedAt { get; set; }
}