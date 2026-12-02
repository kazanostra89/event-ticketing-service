namespace EventTicketingService.Api.Models;

/// <summary>Событие</summary>
public class Event
{
    /// <summary>
    /// Инициализирует новый экземпляр события
    /// </summary>
    /// <param name="title">Наименование</param>
    /// <param name="startAt">Дата начала</param>
    /// <param name="endAt">Дата окончания</param>
    /// <param name="description">Описание</param>
    public Event(string title, DateTimeOffset startAt, DateTimeOffset endAt, string? description = null)
        : this(Guid.NewGuid(), title, startAt, endAt, description) { }

    private Event(Guid id, string title, DateTimeOffset startAt, DateTimeOffset endAt, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Наименование события обязательно для заполнения!", nameof(title));

        if (startAt <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Дата начала события не может быть в прошлом!", nameof(startAt));

        if (endAt <= startAt)
            throw new ArgumentException("Дата окончания события должна быть позже даты начала!", nameof(endAt));

        Id = id;
        Title = title;
        StartAt = startAt;
        EndAt = endAt;
        Description = description;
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

    /// <summary>
    /// Возвращает обновленную копию события
    /// </summary>
    /// <param name="title">Наименование</param>
    /// <param name="startAt">Дата начала</param>
    /// <param name="endAt">Дата окончания</param>
    /// <param name="description">Описание</param>
    /// <returns>Обновленная копия события</returns>
    public Event WithUpdatedData(string title, DateTimeOffset startAt, DateTimeOffset endAt, string? description = null)
        => new Event(Id, title, startAt, endAt, description);
}