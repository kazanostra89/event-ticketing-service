using EventTicketingService.Api.Exceptions;

namespace EventTicketingService.Api.Models;

/// <summary>Событие</summary>
public sealed class Event
{
    /// <summary>
    /// Инициализирует новый экземпляр события
    /// </summary>
    /// <param name="title">Наименование</param>
    /// <param name="startAt">Дата начала</param>
    /// <param name="endAt">Дата окончания</param>
    /// <param name="description">Описание</param>
    public Event(string title, DateTimeOffset startAt, DateTimeOffset endAt, string? description = null)
        : this(Guid.NewGuid(), title, startAt, endAt, description)
    {
        if (startAt <= DateTimeOffset.UtcNow)
            throw new DomainValidationException("Дата начала события не может быть в прошлом!", nameof(StartAt));
    }

    private Event(Guid id, string title, DateTimeOffset startAt, DateTimeOffset endAt, string? description = null)
    {
        if (String.IsNullOrWhiteSpace(title))
            throw new DomainValidationException("Наименование события обязательно для заполнения!", nameof(Title));

        if (endAt <= startAt)
            throw new DomainValidationException("Дата окончания события должна быть позже даты начала!", nameof(EndAt));

        Id = id;
        Title = title;
        StartAt = startAt.ToUniversalTime();
        EndAt = endAt.ToUniversalTime();
        Description = description;
    }

    /// <summary>
    /// Возвращает обновленную копию события
    /// </summary>
    /// <param name="title">Наименование</param>
    /// <param name="startAt">Дата начала</param>
    /// <param name="endAt">Дата окончания</param>
    /// <param name="description">Описание</param>
    /// <returns>Обновленная копия события</returns>
    public Event WithUpdatedData(string title, DateTimeOffset startAt, DateTimeOffset endAt, string? description = null)
    {
        DateTimeOffset startAtUtc = startAt.ToUniversalTime();

        if (startAtUtc != StartAt && startAtUtc <= DateTimeOffset.UtcNow)
            throw new DomainValidationException("Дата начала события не может быть в прошлом!", nameof(StartAt));

        return new Event(Id, title, startAt, endAt, description);
    }


    /// <summary>Идентификатор</summary>
    public Guid Id { get; }

    /// <summary>Наименование</summary>
    public string Title { get; }

    /// <summary>Описание</summary>
    public string? Description { get; }

    /// <summary>Дата начала</summary>
    public DateTimeOffset StartAt { get; }

    /// <summary>Дата окончания</summary>
    public DateTimeOffset EndAt { get; }
}