using Microsoft.AspNetCore.Mvc;

namespace EventTicketingService.Api.DTOs.Request;

/// <summary>Фильтр событий</summary>
public sealed record EventFilter
{
    /// <summary>
    /// Наименование (регистронезависимое)
    /// </summary>
    [FromQuery(Name = "title")]
    public string? Title { get; init; }

    /// <summary>
    /// События, которые начинаются не раньше указанной даты
    /// </summary>
    [FromQuery(Name = "from")]
    public DateTimeOffset? From { get; init; }

    /// <summary>
    /// События, которые заканчиваются не позже указанной даты
    /// </summary>
    [FromQuery(Name = "to")]
    public DateTimeOffset? To { get; init; }
}