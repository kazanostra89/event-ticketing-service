namespace EventTicketingService.Api.Models;

/// <summary>Событие</summary>
public class Event
{
    public Event(string title, DateTime startAt, DateTime endAt, string? description = null)
    {
        Id = Guid.NewGuid();

        Title = title;
        StartAt = startAt;
        EndAt = endAt;
        Description = description;
    }

    /// <summary>Идентификатор</summary>
    public Guid Id { get; }

    /// <summary>Наименование</summary>
    public string Title
    {
        get;
        set
        {
            if (String.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Наименование события обязательно для заполнения!", nameof(Title));

            field = value;
        }
    }

    /// <summary>Описание</summary>
    public string? Description { get; set; }

    /// <summary>Дата начала</summary>
    public DateTime StartAt
    {
        get;
        set
        {
            if (value < DateTime.Now)
                throw new ArgumentException("Дата начала события не может быть в прошлом!", nameof(StartAt));

            if (EndAt != default && value >= EndAt)
                throw new ArgumentException("Дата начала события не может быть позже или равна дате окончания!", nameof(StartAt));

            field = value;
        }
    }

    /// <summary>Дата окончания</summary>
    public DateTime EndAt
    {
        get;
        set
        {
            if (value <= DateTime.Now)
                throw new ArgumentException("Дата окончания события не может быть в прошлом!", nameof(EndAt));

            if (StartAt != default && value <= StartAt)
                throw new ArgumentException("Дата окончания события должна быть позже даты начала!", nameof(EndAt));

            field = value;
        }
    }
}