using EventTicketingService.Api.Exceptions;

namespace EventTicketingService.Api.Models;

/// <summary>Бронь</summary>
public sealed class Booking
{
    /// <summary>
    /// Инициализирует новый экземпляр брони
    /// </summary>
    /// <param name="eventId">Идентификатор события</param>
    public Booking(Guid eventId)
    {
        if (eventId == Guid.Empty)
            throw new DomainValidationException("Идентификатор события не может быть пустым!", nameof(EventId));

        Id = Guid.NewGuid();
        EventId = eventId;
        ProcessedAt = null;
        Status = BookingStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private Booking(Booking booking, BookingStatus status)
    {
        Id = booking.Id;
        Status = status;
        EventId = booking.EventId;
        CreatedAt = booking.CreatedAt;
        ProcessedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Изменить статус брони
    /// </summary>
    /// <param name="status">Статус брони</param>
    /// <returns>Бронь</returns>
    public Booking ChangeStatus(BookingStatus status)
        => new Booking(this, status);


    /// <summary>Идентификатор</summary>
    public Guid Id { get; }

    /// <summary>Идентификатор события</summary>
    public Guid EventId { get; }

    /// <summary>Статус брони</summary>
    public BookingStatus Status { get; }

    /// <summary>Дата создания брони</summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>Дата обработки брони</summary>
    public DateTimeOffset? ProcessedAt { get; }
}