using System.ComponentModel.DataAnnotations;

namespace EventTicketingService.Api.DTOs;

/// <summary>Мероприятие</summary>
public record EventRequest
{
    /// <summary>Наименование</summary>
    [Required(ErrorMessage = "Наименование мероприятия обязательно для заполнения!")]
    [StringLength(150, MinimumLength = 3)]
    public required string Title { get; init; }

    /// <summary>Описание</summary>
    [StringLength(1500, ErrorMessage = "Описание не должно превышать 1500 символов!")]
    public string? Description { get; init; }

    /// <summary>Дата начала</summary>
    [Required(ErrorMessage = "Дата начала мероприятия обязательна!")]
    public required DateTime StartAt { get; init; }

    /// <summary>Дата окончания</summary>
    [Required(ErrorMessage = "Дата окончания мероприятия обязательна!")]
    public required DateTime EndAt { get; init; }
}